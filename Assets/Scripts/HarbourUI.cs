using UnityEngine;

namespace Harbour {
    public partial class HarbourGame {
        GUIStyle bodyStyle,smallStyle,headingStyle,titleStyle,buttonStyle,tagStyle;
        readonly Color ink=new Color(.83f,.87f,.87f), mutedInk=new Color(.49f,.6f,.62f), gold=new Color(.91f,.67f,.33f), aqua=new Color(.34f,.75f,.76f);
        void InitStyles() {
            if(bodyStyle!=null) return;
            var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            bodyStyle=new GUIStyle { font=font,fontSize=20,wordWrap=true,richText=false }; bodyStyle.normal.textColor=ink;
            smallStyle=new GUIStyle(bodyStyle) {fontSize=16}; smallStyle.normal.textColor=mutedInk;
            headingStyle=new GUIStyle(bodyStyle) {fontSize=30,fontStyle=FontStyle.Bold};
            titleStyle=new GUIStyle(bodyStyle) {fontSize=74,fontStyle=FontStyle.Bold};
            tagStyle=new GUIStyle(bodyStyle) {fontSize=15,fontStyle=FontStyle.Bold}; tagStyle.normal.textColor=gold;
            buttonStyle=new GUIStyle(bodyStyle) {fontSize=19,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(20,16,4,4)};
        }
        void OnGUI() {
            InitStyles();
            float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1440*scale)/2,(Screen.height-900*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(mode==Mode.Title) DrawTitle();
            else {
                if(mode==Mode.Play) DrawHud();
                if(mode==Mode.Play) DrawPlay();
                if(mode==Mode.Dialogue) DrawDialogue();
                if(mode==Mode.Journal) DrawJournal();
                if(mode==Mode.Pause) DrawPause();
                if(mode==Mode.Ending) DrawEnding();
                if(mode==Mode.Defeat) DrawDefeat();
            }
            if(Time.unscaledTime<toastUntil && (mode==Mode.Play || mode==Mode.Pause || mode==Mode.Title)) {
                Fill(new Rect(350,106,740,70),new Color(.025f,.06f,.07f,.95f));
                Label(new Rect(372,120,696,50),toast,smallStyle,ink);
            }
        }
        void Fill(Rect r,Color color) { var old=GUI.color; GUI.color=color; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old; }
        void Label(Rect r,string text,GUIStyle style,Color? color=null) {
            Color old=style.normal.textColor;
            if(color.HasValue) style.normal.textColor=color.Value;
            GUI.Label(r,text,style); style.normal.textColor=old;
        }
        void Eyebrow(float x,float y,string text) { Label(new Rect(x,y,1000,28),text,tagStyle); }
        bool Button(Rect r,string text,bool enabled=true) {
            Fill(r,enabled?new Color(.075f,.13f,.15f,.97f):new Color(.065f,.08f,.09f,.97f));
            Fill(new Rect(r.x,r.y,3,r.height),enabled?aqua:new Color(.2f,.25f,.27f));
            bool was=GUI.enabled; GUI.enabled=enabled;
            bool clicked=GUI.Button(r,text,buttonStyle); GUI.enabled=was; return clicked;
        }
        void Backdrop() { Fill(new Rect(-200,-200,1840,1300),new Color(.005f,.015f,.025f,.94f)); }
        void DrawTitle() {
            Fill(new Rect(0,0,680,900),new Color(.015f,.035f,.045f,.93f));
            Fill(new Rect(0,0,8,900),gold);
            Eyebrow(70,95,"AN INVESTIGATIVE ACTION RPG  /  PLAYABLE PROTOTYPE");
            Label(new Rect(65,165,610,190),"HARBOUR\nOF GHOSTS",titleStyle);
            Fill(new Rect(70,380,70,3),gold);
            Label(new Rect(70,415,505,100),"Six missing witnesses. One sealed archive.\nSomeone you trust signed the order.",bodyStyle);
            Eyebrow(70,545,"DAYA, ODISHA COAST  /  02:17 AM");
            if(Button(new Rect(70,600,480,58),"Begin investigation")) Begin();
            if(Button(new Rect(70,674,480,58),"Continue saved case",SaveExists)) Load();
            if(Button(new Rect(70,748,230,48),"Quit")) Application.Quit();
            Label(new Rect(70,825,530,40),"Third person  /  Exploration  /  Three endings",smallStyle);
            Label(new Rect(975,825,400,45),"HEADPHONES RECOMMENDED\nEnvironment art preview · English dialogue",smallStyle);
        }
        void DrawHud() {
            Fill(new Rect(30,25,650,70),new Color(.015f,.035f,.045f,.88f));
            Eyebrow(48,35,"01  /  THE LAST MANIFEST");
            Label(new Rect(48,61,610,28),Objective,smallStyle,ink);
            Fill(new Rect(1100,25,310,70),new Color(.015f,.035f,.045f,.88f));
            Label(new Rect(1120,37,275,25),"DAYA  /  "+state.evidence.Count+" OF 4 CLUES",tagStyle,aqua);
            Fill(new Rect(1120,75,250,4),new Color(.22f,.28f,.29f));
            Fill(new Rect(1120,75,250*state.health/100f,4),state.health>35?aqua:new Color(.9f,.35f,.25f));
        }
        void DrawPlay() {
            Fill(new Rect(35,837,1370,38),new Color(.015f,.035f,.045f,.84f));
            Label(new Rect(54,848,1330,25),"WASD  Move     MOUSE  Look     SHIFT  Sprint     E  Interact     J  Journal     F  Light     CLICK  Strike     ESC  Pause",smallStyle,ink);
            // An unobtrusive centre mark helps aim movement and interactions.
            Fill(new Rect(718,448,4,4),new Color(.75f,.84f,.83f,.65f));
            if(nearest) {
                Fill(new Rect(460,730,520,73),new Color(.015f,.045f,.055f,.96f));
                Fill(new Rect(460,730,3,73),gold);
                Label(new Rect(480,743,40,40),"[E]",headingStyle,gold);
                Label(new Rect(550,752,410,45),nearest.caption,bodyStyle);
            }
            if(!state.guardResolved && state.gateOpen && Vector3.Distance(player.transform.position,enforcer.transform.position)<7) {
                Fill(new Rect(520,200,400,62),new Color(.03f,.04f,.05f,.94f));
                Label(new Rect(540,211,360,25),enforcer.winding?"RAGHAV  /  STRIKE INCOMING — STEP BACK":"RAGHAV  /  [E] TALK OR [CLICK] STRIKE",tagStyle,enforcer.winding?new Color(1,.4f,.25f):gold);
                Fill(new Rect(540,247,360*state.guardHealth/100f,4),gold);
            }
        }
        void DrawDialogue() {
            bool closeup=conversationTarget;
            if(closeup) Fill(new Rect(130,405,1180,495),new Color(.005f,.015f,.025f,.94f));
            else Backdrop();
            Eyebrow(170,closeup?420:150,"DAYA / CONVERSATION & CONSEQUENCE");
            Label(new Rect(170,closeup?453:200,1100,closeup?45:80),speaker,headingStyle,gold);
            Label(new Rect(170,closeup?505:280,1100,closeup?100:155),dialogue,bodyStyle);
            float y=closeup?615:460;
            for(int i=0;i<choices.Count;i++) {
                var choice=choices[i];
                if(Button(new Rect(170,y,1100,59),(i+1)+"   "+choice.label,choice.enabled)) { choice.action(); break; }
                if(!choice.enabled && !string.IsNullOrEmpty(choice.note)) Label(new Rect(195,y+61,1060,27),choice.note,smallStyle,gold);
                y+=choice.enabled?76:100;
            }
            Label(new Rect(170,860,1000,25),"Choose with number keys or mouse. ESC closes this conversation.",smallStyle);
        }
        void DrawJournal() {
            Backdrop();
            Eyebrow(70,45,"ARJUN / FIELD NOTES");
            Label(new Rect(70,87,800,60),"The last manifest",headingStyle);
            if(Button(new Rect(1150,52,220,48),"Return  [J]")) SetMode(Mode.Play);
            Label(new Rect(70,150,820,70),Objective,bodyStyle,aqua);
            Label(new Rect(70,230,850,35),"EVIDENCE  /  "+state.evidence.Count+" COLLECTED",tagStyle);
            journalScroll=GUI.BeginScrollView(new Rect(60,275,850,550),journalScroll,new Rect(0,0,810,Mathf.Max(550,state.evidence.Count*155)));
            float y=0;
            foreach(var info in EvidenceInfo.All) if(state.Has(info.id)) {
                Fill(new Rect(10,y,790,140),new Color(.04f,.085f,.10f,.95f));
                Label(new Rect(28,y+12,748,30),info.title,bodyStyle,gold);
                Label(new Rect(28,y+46,748,90),info.text,smallStyle,ink); y+=155;
            }
            if(state.evidence.Count==0) Label(new Rect(20,10,770,130),"Nothing collected yet. Look for small amber markers near objects. Approach and press E.\n\nMeera is west of the street. The loading yard is east; Warehouse 03 is north.",bodyStyle);
            GUI.EndScrollView();
            Fill(new Rect(950,150,420,680),new Color(.035f,.07f,.085f,.97f));
            Eyebrow(974,175,"PEOPLE & PROMISES");
            Label(new Rect(974,220,370,90),"Meera: "+state.MeeraRelationship+"\nDev: "+state.DevRelationship,bodyStyle);
            Label(new Rect(974,320,370,90),"Protect witness names: "+(state.threatened?"Trust broken":state.promised?"Promised":"Not promised")+"\nWarehouse access: "+(state.gateOpen?"Open":state.keycard?"Keycard":state.Has("panel")?"Bypass found":"Needed"),smallStyle,ink);
            Eyebrow(974,430,"POSSIBLE RESOLUTIONS");
            Label(new Rect(974,475,370,100),"DAYBREAK  "+(state.CanPublish?"[AVAILABLE]":"[LOCKED]")+"\nLedger + recording + Meera's trust + promise kept",smallStyle,state.CanPublish?aqua:ink);
            Label(new Rect(974,595,370,80),"GHOST PROTOCOL  "+(state.CanDisappear?"[AVAILABLE]":"[LOCKED]")+"\nPhotograph + Meera's trust",smallStyle,state.CanDisappear?aqua:ink);
            Label(new Rect(974,695,370,75),"THE OFFICIAL STORY  [AVAILABLE]\nDeliver the archive to Dev",smallStyle,ink);
            Label(new Rect(70,855,1200,27),"Trust tip: promise Meera, find the photograph and either the ledger or recording, then return to her.",smallStyle,gold);
        }
        void DrawPause() {
            Backdrop(); Eyebrow(170,110,"INVESTIGATION PAUSED");
            Label(new Rect(170,156,700,70),"Take a breath.",titleStyle);
            if(Button(new Rect(170,300,450,58),"Resume  [ESC]")) SetMode(Mode.Play);
            if(Button(new Rect(170,377,450,58),"Save case  [F5]")) Save();
            if(Button(new Rect(170,454,450,58),"Load saved case  [F9]",SaveExists)) Load();
            if(Button(new Rect(170,531,450,58),muted?"Sound: muted  [M]":"Sound: on  [M]")) { muted=!muted; AudioListener.volume=muted?0:1; }
            if(Button(new Rect(170,608,450,58),"Restart investigation")) Restart();
            if(Button(new Rect(170,685,450,58),"Quit to desktop")) Application.Quit();
            Eyebrow(780,300,"CONTROLS");
            Label(new Rect(780,348,500,420),"W A S D   Move\nMouse   Orbit camera\nLeft Shift   Sprint\nE   Inspect / speak / use\nJ   Open case journal\nF   Toggle flashlight\nLeft click   Close-range strike\n1–4   Dialogue choices\nF5 / F9   Save / load\nM   Mute sound\nESC   Pause / close panel",bodyStyle);
            Label(new Rect(170,810,1060,50),"Saving uses one local slot. Restart begins a fresh case; it does not overwrite your save until you save again.",smallStyle);
        }
        void DrawEnding() {
            Backdrop(); Eyebrow(170,150,"CASE CLOSED  /  ONE OF THREE ENDINGS");
            Label(new Rect(165,223,1120,110),endingTitle,titleStyle,gold);
            Fill(new Rect(170,365,80,3),gold);
            Label(new Rect(170,410,1060,180),endingBody,headingStyle);
            Label(new Rect(170,650,1050,60),"Evidence: "+state.evidence.Count+" / 4     Meera: "+state.MeeraRelationship+"     Dev: "+state.DevRelationship,smallStyle,aqua);
            if(Button(new Rect(170,740,400,60),"Start a different investigation")) Restart();
            if(Button(new Rect(600,740,300,60),"Load saved case",SaveExists)) Load();
            if(Button(new Rect(930,740,280,60),"Quit")) Application.Quit();
        }
        void DrawDefeat() {
            Backdrop(); Eyebrow(170,230,"INVESTIGATION INTERRUPTED");
            Label(new Rect(170,290,1100,100),"Outmatched.",titleStyle);
            Label(new Rect(170,425,1050,110),"Raghav's strikes have a visible windup. Step back, then move in to strike. Or find the recording in the west service alley and settle this without violence.",bodyStyle);
            if(Button(new Rect(170,610,500,64),"Retry from warehouse entrance  [R]")) RetryEncounter();
            if(Button(new Rect(700,610,420,64),"Load saved case",SaveExists)) Load();
        }
    }
}
