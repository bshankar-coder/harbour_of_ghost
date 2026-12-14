using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Harbour {
    public partial class HarbourGame : MonoBehaviour {
        public enum Mode { Title, Play, Dialogue, Journal, Pause, Ending, Defeat }
        public Mode mode = Mode.Title;
        public CaseState state = new CaseState();
        public ThirdPersonAgent player;
        public Enforcer enforcer;
        public GameObject gate;
        public Interest guardInterest;
        public readonly List<Interest> interests = new List<Interest>();
        public Interest nearest;
        public Transform conversationTarget { get; private set; }
        public string toast="", speaker="", dialogue="", endingTitle="", endingBody="";
        float toastUntil;
        readonly List<Choice> choices=new List<Choice>();
        Vector2 journalScroll;
        public bool muted;
        string SavePath { get { return string.IsNullOrEmpty(smokeSaveOverride)?Path.Combine(Application.persistentDataPath,"harbour-case.json"):smokeSaveOverride; } }
        class Choice {
            public string label, note; public Action action; public bool enabled;
            public Choice(string l,Action a,bool e=true,string n="") { label=l; action=a; enabled=e; note=n; }
        }
        void Awake() {
            QualitySettings.SetQualityLevel(Mathf.Min(2,QualitySettings.names.Length-1));
            QualitySettings.pixelLightCount=8; QualitySettings.shadowDistance=45; QualitySettings.antiAliasing=2;
            Application.targetFrameRate=60;
            HarbourWorld.Build(this);
            SetMode(Mode.Title);
        }
        void Update() {
            if(mode==Mode.Play) {
                FindNearest();
                if(Input.GetKeyDown(KeyCode.E) && nearest) Interact(nearest.id);
                if(Input.GetKeyDown(KeyCode.J)) SetMode(Mode.Journal);
                if(Input.GetKeyDown(KeyCode.F5)) Save();
                if(Input.GetKeyDown(KeyCode.F9)) Load();
            } else if(mode==Mode.Dialogue) {
                for(int i=0;i<Mathf.Min(choices.Count,5);i++) {
                    if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)) && choices[i].enabled) { choices[i].action(); break; }
                }
            } else if(mode==Mode.Journal && Input.GetKeyDown(KeyCode.J)) SetMode(Mode.Play);
            if(Input.GetKeyDown(KeyCode.Escape)) {
                if(mode==Mode.Play) SetMode(Mode.Pause);
                else if(mode==Mode.Pause || mode==Mode.Journal || mode==Mode.Dialogue) SetMode(Mode.Play);
            }
            if(mode==Mode.Defeat && Input.GetKeyDown(KeyCode.R)) RetryEncounter();
            if(Input.GetKeyDown(KeyCode.M)) { muted=!muted; AudioListener.volume=muted?0:1; }
        }
        public void SetMode(Mode next) {
            mode=next;
            if(next!=Mode.Dialogue) conversationTarget=null;
            Cursor.lockState=next==Mode.Play?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=next!=Mode.Play;
        }
        void FindNearest() {
            nearest=null; float best=float.MaxValue;
            foreach(var item in interests) {
                if(!item || !item.gameObject.activeInHierarchy || state.Has(item.id)) continue;
                if(item.id=="gate" && state.gateOpen) continue;
                if(item.id=="sethu" && state.guardResolved) continue;
                Vector3 flat=item.transform.position-player.transform.position; flat.y=0;
                float d=flat.magnitude;
                if(d>=item.radius || d>=best) continue;
                // Do not interact through warehouse walls or props.
                Vector3 origin=player.transform.position+Vector3.up*1.5f;
                Vector3 target=item.transform.position;
                if(item.id=="meera" || item.id=="dev" || item.id=="sethu") target+=Vector3.up*1.35f;
                RaycastHit hit;
                if(Physics.Linecast(origin,target,out hit,~(1<<2),QueryTriggerInteraction.Ignore)) {
                    if(hit.collider.gameObject!=item.gameObject && !hit.collider.transform.IsChildOf(item.transform)) continue;
                }
                nearest=item; best=d;
            }
        }
        public void Begin() { SetMode(Mode.Play); Notify("Find Meera in the west courtyard, or speak to Dev by his car. [J] opens your case journal.",8); }
        public void Notify(string message,float seconds=4) { toast=message; toastUntil=Time.unscaledTime+seconds; }
        void Talk(string name,string text,params Choice[] options) {
            conversationTarget=null;
            string id=name=="MEERA"?"meera":name=="DEV" || name.StartsWith("DEV /")?"dev":name=="RAGHAV" || name.StartsWith("RAGHAV /")?"sethu":null;
            if(id!=null) foreach(var item in interests) {
                if(item && item.id==id) { conversationTarget=item.transform; break; }
            }
            if(conversationTarget) {
                var actor=conversationTarget.GetComponentInChildren<HarbourActor>();
                Vector3 facing=Vector3.ProjectOnPlane(player.transform.position-conversationTarget.position,Vector3.up);
                if(actor && facing.sqrMagnitude>.01f) actor.transform.rotation=Quaternion.LookRotation(facing);
            }
            speaker=name; dialogue=text; choices.Clear(); choices.AddRange(options); SetMode(Mode.Dialogue);
        }
        Choice Leave(string label="Leave conversation") { return new Choice(label,()=>SetMode(Mode.Play)); }
        void Interact(string id) {
            foreach(var info in EvidenceInfo.All) if(info.id==id) {
                state.Add(id); RefreshWorld();
                Talk("EVIDENCE FOUND  /  "+info.title,info.text,Leave("Record in journal and continue"));
                return;
            }
            switch(id) {
                case "meera": Meera(); break;
                case "dev": Dev(); break;
                case "sethu": Raghav(); break;
                case "gate":
                    if(state.keycard || state.Has("panel")) { state.gateOpen=true; RefreshWorld(); Notify("Warehouse access granted. Raghav is ahead — press E to speak before approaching too closely.",7); }
                    else Talk("WAREHOUSE 03 / SEALED","A card reader blinks beside an emergency release. Meera may have access. A maintenance diagram is usually kept near the east service corner.",Leave());
                    break;
                case "archive":
                    if(!state.guardResolved) Talk("ARCHIVE / LOCAL LOCK","Raghav still controls the terminal. Speak to him or incapacitate him before accessing the archive.",Leave());
                    else Archive();
                    break;
            }
        }
        void Meera() {
            if(state.threatened) {
                Talk("MEERA","You have the card. That's all you're getting from me. Don't pretend this was trust.",Leave()); return;
            }
            if(state.meeraTrust) {
                Talk("MEERA","The card is yours. If you publish anything, take their names out first. If the whole system is rotten... I can get us out through the fishing jetty.",Leave()); return;
            }
            if(state.promised && state.Has("photo") && (state.Has("ledger") || state.Has("tape"))) {
                Talk("MEERA","That's my brother's photograph. You found what they tried to bury. Will you still protect the witnesses when the truth becomes useful to you?",
                    new Choice("Keep my promise. Their names stay protected.",()=>{ state.meeraTrust=true; state.keycard=true; Talk("MEERA","Then take this access card. The archive is in Warehouse 03. If you need to disappear, come with their names intact. I know a way out.",Leave("Accept card and continue")); }),
                    new Choice("I can't promise that. Just give me access.",()=>Pressure()),Leave("I need time to think"));
                return;
            }
            Talk("MEERA",state.promised?"I need proof, Arjun. My brother left something behind this courtyard. The cargo ledger is in the east loading yard. Bring me something I can believe.":"They say my brother moved contraband. He moved people who needed help. Before I tell you anything, promise you won't turn their names into tomorrow's headlines.",
                new Choice(state.promised?"Remind me where to look":"I promise. I'll protect their identities.",()=>{ state.promised=true; Talk("MEERA","Look behind this courtyard for what my brother left. Then check the east loading yard and the west service alley. Bring the photograph and evidence of what happened; I'll know you mean it.",Leave()); }),
                new Choice("Pressure her into giving you the card. [Breaks trust]",()=>Pressure()),Leave());
        }
        void Pressure() { state.threatened=true; state.meeraTrust=false; state.keycard=true; Talk("MEERA","Fine. Take the card. My brother trusted the wrong people too.",Leave()); }
        void Dev() {
            Talk("DEV / FORMER HANDLER",state.devChallenged?"You heard an order on a recording. You don't know the operation behind it. Bring me the archive and let me clean this up.":"Warehouse 03. Recover the archive and bring it to me. Don't let a dockside story turn you against the people who kept you alive.",
                new Choice("You'll get the archive. I trust you.",()=>{ state.devTrusted=true; Talk("DEV","Good. I'll make sure your suspension disappears with this mess. Get access through Meera or find the service release.",Leave()); }),
                new Choice("The recording has your voice. Explain the transfer.",()=>{ state.devChallenged=true; state.devTrusted=false; Talk("DEV","I authorized a relocation. What happened after that was outside my brief. Whatever Meera told you, this has to stay inside the department.",Leave()); },state.Has("tape"),"Requires: Recorded transfer"),Leave());
        }
        void Raghav() {
            Talk("RAGHAV / WAREHOUSE SECURITY","One more step and I put you down. I know what you people do to witnesses. You're not erasing anyone tonight.",
                new Choice("Play Dev's recording. We were both lied to.",()=>{ state.guardResolved=true; RefreshWorld(); Talk("RAGHAV","That voice... They told me the transfer was safe. Take the archive. Make sure someone remembers who was inside.",Leave("Resolve peacefully and continue")); },state.Has("tape"),"Requires: Recorded transfer from west service alley"),
                new Choice("I'll come back with proof.",()=>{ player.Teleport(new Vector3(0,.15f,12)); SetMode(Mode.Play); }),
                new Choice("Stand aside, or I'll make you.",()=>{ SetMode(Mode.Play); Notify("Raghav is hostile. Left click strikes nearby; step away during his windup. You can still retreat.",6); }));
        }
        void Archive() {
            Talk("THE LAST MANIFEST / FINAL DECISION","The archive contains names, orders, and proof of an off-book detention network. There is enough here to destroy careers — and expose every surviving witness. Choose what leaves this room.",
                new Choice("DAYBREAK — Publish the evidence with witness names redacted.",()=>Finish("DAYBREAK","You release the orders and the manifest, with every witness identity removed. Dev's network can no longer hide behind silence. Meera receives a call from the fishing jetty: her brother is alive. The city wakes to a scandal. For once, the missing have someone on their side."),state.CanPublish,"Needs ledger + recording + Meera's trust + your promise kept"),
                new Choice("GHOST PROTOCOL — Secure the names and disappear with Meera.",()=>Finish("GHOST PROTOCOL","You take the witness list offline and leave through Meera's fishing jetty. By sunrise, six people have new names. The network survives, and your own identity becomes a liability. Meera sits beside you as Daya disappears into the haze. You saved people; the larger truth will have to wait."),state.CanDisappear,"Needs the photograph + Meera's trust"),
                new Choice("THE OFFICIAL STORY — Deliver the complete archive to Dev.",()=>Finish("THE OFFICIAL STORY","Your badge is returned before breakfast. The archive enters official custody and is never seen again. Meera stops answering your calls. The missing witnesses remain a footnote in a closed investigation. Dev shakes your hand: 'You did the right thing.' You wish you believed him.")),
                Leave("Step away. There may be more to discover."));
        }
        void Finish(string title,string body) { endingTitle=title; endingBody=body; SetMode(Mode.Ending); }
        public void Strike() {
            if(state.guardResolved || !state.gateOpen) return;
            Vector3 offset=enforcer.transform.position-player.transform.position; offset.y=0;
            if(offset.magnitude<2.5f && Vector3.Dot(player.visual.forward,offset.normalized)>.05f) {
                state.guardHealth=Mathf.Max(0,state.guardHealth-25); Notify("Strike landed. Raghav: "+state.guardHealth+" / 100",1.4f);
                if(state.guardHealth<=0) { state.guardResolved=true; RefreshWorld(); Notify("Raghav is incapacitated. The archive is accessible.",5); }
            }
        }
        public void Damage(float amount) {
            state.health=Mathf.Max(0,state.health-amount); Notify("Raghav hit you. Step back when he prepares a strike.",2);
            if(state.health<=0) SetMode(Mode.Defeat);
        }
        public void RetryEncounter() { state.health=100; state.guardHealth=100; player.Teleport(new Vector3(0,.15f,12)); enforcer.transform.position=new Vector3(0,0,17); SetMode(Mode.Play); }
        public void Restart() {
            state=new CaseState(); player.Teleport(new Vector3(0,.15f,-19)); player.yaw=0; player.pitch=17;
            enforcer.transform.position=new Vector3(0,0,17); enforcer.transform.rotation=Quaternion.identity;
            toast=""; RefreshWorld(); Begin();
        }
        public void RefreshWorld() {
            gate.SetActive(!state.gateOpen);
            foreach(var item in interests) if(item.marker) item.marker.gameObject.SetActive(!state.Has(item.id));
            if(enforcer) {
                var collider=enforcer.GetComponent<Collider>(); if(collider) collider.enabled=!state.guardResolved;
                enforcer.visual.localRotation=state.guardResolved && state.guardHealth<=0?Quaternion.Euler(0,0,80):Quaternion.identity;
            }
        }
        public void Save() {
            try {
                Vector3 p=player.transform.position; state.x=p.x; state.y=p.y; state.z=p.z; state.yaw=player.yaw;
                File.WriteAllText(SavePath,JsonUtility.ToJson(state,true)); Notify("Case saved.");
            } catch(Exception e) { Notify("Save failed: "+e.Message,7); }
        }
        public void Load() {
            try {
                if(!File.Exists(SavePath)) { Notify("No saved case yet. Press F5 while playing."); return; }
                var loaded=JsonUtility.FromJson<CaseState>(File.ReadAllText(SavePath));
                if(loaded==null || loaded.version!=1 || loaded.evidence==null) throw new Exception("Unsupported save format.");
                state=loaded; state.health=Mathf.Clamp(state.health,1,100); state.guardHealth=Mathf.Clamp(state.guardHealth,0,100);
                player.Teleport(new Vector3(state.x,state.y,state.z)); player.yaw=state.yaw;
                enforcer.transform.position=new Vector3(0,0,17); RefreshWorld(); SetMode(Mode.Play); Notify("Saved case restored.");
            } catch(Exception e) { Notify("Load failed: "+e.Message,7); }
        }
        public string Objective {
            get {
                if(state.guardResolved) return "Access the witness archive at the rear of Warehouse 03.";
                if(state.gateOpen) return "Resolve the confrontation with Raghav. Evidence can prevent a fight.";
                if(state.keycard || state.Has("panel")) return "Open Warehouse 03 at the north end of the street.";
                return "Explore the harbour. Find evidence and earn access to Warehouse 03.";
            }
        }
        public bool SaveExists { get { return File.Exists(SavePath); } }
    }
}
