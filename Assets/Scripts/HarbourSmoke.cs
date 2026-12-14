using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Harbour {
    public partial class HarbourGame {
        string smokeFolder;
        int smokeChecks, smokeErrors;
        bool smokeRunning;
        string smokeSaveOverride;
        IEnumerator Start() {
            string[] args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--smoke-test");
            if(index<0) yield break;
            smokeFolder=index+1<args.Length?args[index+1]:Path.Combine(Application.dataPath,"..","Smoke");
            Directory.CreateDirectory(smokeFolder);
            smokeSaveOverride=Path.Combine(smokeFolder,"test-save.json");
            Application.runInBackground=true;
            smokeRunning=true; Application.logMessageReceived+=SmokeLog;
            IEnumerator run=RunSmoke();
            while(true) {
                bool more=false; Exception failure=null;
                try { more=run.MoveNext(); } catch(Exception e) { failure=e; }
                if(failure!=null) {
                    File.WriteAllText(Path.Combine(smokeFolder,"result.txt"),"FAILED after "+smokeChecks+" checks\n"+failure);
                    Debug.LogError("HARBOUR_SMOKE_FAILED "+failure); Application.Quit(1); yield break;
                }
                if(!more) break;
                yield return run.Current;
            }
            Application.logMessageReceived-=SmokeLog; smokeRunning=false;
            File.WriteAllText(Path.Combine(smokeFolder,"result.txt"),smokeChecks+" runtime checks passed. Errors: "+smokeErrors+"\nRenderer: "+SystemInfo.graphicsDeviceName+"\n");
            Debug.Log("HARBOUR_SMOKE_OK "+smokeChecks); Application.Quit(0);
        }
        void SmokeLog(string message,string trace,LogType type) {
            if(smokeRunning && (type==LogType.Error || type==LogType.Exception || type==LogType.Assert)) smokeErrors++;
        }
        void SmokeCheck(bool condition,string label) {
            if(!condition) throw new Exception(label);
            smokeChecks++; Debug.Log("SMOKE_PASS "+label);
        }
        void SmokeApproach(string id,Vector3 position) {
            SetMode(Mode.Play); player.Teleport(position+Vector3.up*.1f); Physics.SyncTransforms(); FindNearest();
            SmokeCheck(nearest && nearest.id==id,"Reachable interaction: "+id+" (nearest="+(nearest?nearest.id:"none")+")");
            Interact(id);
        }
        void SmokeChoose(int index) {
            SmokeCheck(mode==Mode.Dialogue && index<choices.Count && choices[index].enabled,"Dialogue choice "+index+" is available");
            choices[index].action();
        }
        IEnumerator Shot(string name) {
            yield return new WaitForSeconds(.25f);
            ScreenCapture.CaptureScreenshot(Path.Combine(smokeFolder,name+".png"));
            yield return new WaitForSeconds(.4f);
        }
        IEnumerator RunSmoke() {
            yield return new WaitForSeconds(1);
            SmokeCheck(mode==Mode.Title && player && enforcer && gate,"Title and world initialize");
            SmokeCheck(interests.Count==9,"All nine interactions are present");
            foreach(string name in new[]{"Asphalt","Concrete","Steel"}) {
                var material=HarbourArt.Surface(name);
                SmokeCheck(material && material.shader.isSupported && material.mainTexture && material.GetTexture("_BumpMap"),"PBR surface is loaded and supported: "+name);
            }
            foreach(string name in new[]{"Crate","Drum","Barrier"}) {
                var prefab=Resources.Load<GameObject>("HarbourArt/"+name);
                var renderer=prefab?prefab.GetComponentInChildren<MeshRenderer>():null;
                var mesh=prefab?prefab.GetComponentInChildren<MeshFilter>():null;
                SmokeCheck(renderer && mesh && mesh.sharedMesh && mesh.sharedMesh.vertexCount>24 && renderer.sharedMaterial.mainTexture,
                    "Authored textured FBX available: "+name);
            }
            var reflections=FindAnyObjectByType<ReflectionProbe>();
            SmokeCheck(reflections && reflections.texture,"Local reflection capture is available");
            foreach(string name in new[]{"Arjun","Meera","Dev","Raghav"}) {
                var prefab=Resources.Load<GameObject>("HarbourCharacters/"+name);
                var animator=prefab?prefab.GetComponentInChildren<Animator>():null;
                var skin=prefab?prefab.GetComponentInChildren<SkinnedMeshRenderer>():null;
                SmokeCheck(animator && animator.avatar && animator.avatar.isHuman && animator.runtimeAnimatorController && skin && skin.sharedMaterial.mainTexture,
                    "Textured animated humanoid loaded: "+name);
            }
            var sedan=GameObject.Find("Sedan(Clone)");
            SmokeCheck(sedan && sedan.GetComponent<BoxCollider>() && sedan.GetComponentsInChildren<MeshFilter>().Length>15,
                "Detailed sedan and collision proxy loaded");
            var sea=GameObject.Find("Animated coastal water");
            SmokeCheck(sea && sea.GetComponent<MeshFilter>().sharedMesh.vertexCount>1000 && sea.GetComponent<Renderer>().sharedMaterial.shader.isSupported,
                "Animated water grid and shader loaded");
            SmokeCheck(player.view.GetComponent<HarbourLens>() && Shader.Find("Harbour/Lens").isSupported,"Camera grading and bloom shader available");
            yield return Shot("01-title");
            Begin();
            yield return null; yield return null;
            SmokeCheck(Vector3.Distance(player.view.transform.position,player.transform.position+Vector3.up*1.55f)<2.5f,
                "Exploration camera stays close over the shoulder");
            var actor=player.visual.GetComponent<HarbourActor>();
            var motion=actor.animator;
            Transform foot=motion.GetBoneTransform(HumanBodyBones.LeftFoot);
            Vector3 rootBefore=player.visual.position;
            motion.SetFloat("Speed",3.4f); motion.Play("Locomotion",0,.1f); motion.Update(.15f);
            Quaternion footBefore=foot.localRotation; motion.Update(.30f);
            SmokeCheck(Quaternion.Angle(footBefore,foot.localRotation)>1,"Retargeted walk animates the skeleton");
            SmokeCheck(Vector3.Distance(rootBefore,player.visual.position)<.01f,"In-place locomotion does not move the gameplay root");
            motion.SetFloat("Speed",0);
            Transform shoulder=motion.GetBoneTransform(HumanBodyBones.RightUpperArm);
            Transform hand=motion.GetBoneTransform(HumanBodyBones.RightHand);
            float reachBefore=Vector3.Dot(hand.position-shoulder.position,player.visual.forward);
            actor.Strike(); yield return new WaitForSeconds(.26f);
            SmokeCheck(Vector3.Dot(hand.position-shoulder.position,player.visual.forward)>reachBefore+.15f,
                "Strike pose extends the rigged arm forwards");
            ScreenCapture.CaptureScreenshot(Path.Combine(smokeFolder,"13-strike.png"));
            yield return new WaitForSeconds(.4f);
            SetMode(Mode.Pause); yield return null; yield return null;
            SmokeCheck(motion.speed==0,"Character animation pauses with gameplay");
            SetMode(Mode.Play);
            float oldZ=player.transform.position.z;
            for(int i=0;i<45;i++) { player.body.Move(Vector3.forward*.06f); yield return null; }
            SmokeCheck(player.transform.position.z>oldZ+2,"CharacterController moves on harbour ground");
            yield return Shot("02-harbour");
            player.Teleport(new Vector3(8,.1f,-8)); player.yaw=40;
            yield return Shot("07-cargo-art");
            player.Teleport(new Vector3(-10,.1f,12)); player.yaw=0;
            yield return Shot("08-drum-art");
            player.Teleport(new Vector3(3,.1f,-21)); player.yaw=45; player.pitch=10;
            yield return Shot("09-sedan");
            player.Teleport(new Vector3(-6,.1f,-6.8f)); player.yaw=-45; player.pitch=9;
            yield return new WaitForSeconds(.8f);
            yield return Shot("10-meera");
            player.Teleport(new Vector3(19,.1f,-5)); player.yaw=90; player.pitch=17;
            yield return Shot("11-waterfront");
            player.Teleport(new Vector3(0,.1f,-16)); player.yaw=180; player.pitch=8;
            yield return Shot("12-arjun");
            player.yaw=0; player.pitch=17;

            player.Teleport(new Vector3(0,.1f,8));
            for(int i=0;i<45;i++) { player.body.Move(Vector3.forward*.06f); yield return null; }
            SmokeCheck(player.transform.position.z<9.6f && player.transform.position.z>9,"Locked gate blocks physical movement");
            player.Teleport(new Vector3(-11,.1f,1)); player.yaw=90;
            yield return null; yield return null;
            SmokeCheck(Vector3.Distance(player.view.transform.position,player.transform.position+Vector3.up*1.55f)<3,"Camera retracts before intersecting a building");
            player.yaw=0;

            foreach(string npcId in new[]{"meera","dev","sethu"}) {
                var npc=interests.Find(item=>item.id==npcId);
                SmokeApproach(npcId,npc.transform.position+Vector3.back*2);
                yield return null; yield return null;
                var head=npc.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.Head);
                Vector3 face=player.view.WorldToViewportPoint(head.position);
                SmokeCheck(conversationTarget==npc.transform && Vector3.Distance(player.view.transform.position,head.position)<2
                    && player.view.fieldOfView==45 && face.z>0 && face.x>.1f && face.x<.9f && face.y>.55f && face.y<.95f,
                    "Conversation close-up frames face above dialogue: "+npcId);
                yield return Shot("14-dialogue-"+npcId);
                SetMode(Mode.Play); yield return null; yield return null;
                SmokeCheck(!conversationTarget && player.view.fieldOfView==60,"Closing conversation restores exploration camera: "+npcId);
            }
            SmokeApproach("meera",new Vector3(-8,0,-6.5f)); SmokeChoose(0);
            SmokeCheck(state.promised && !state.meeraTrust,"Promise is remembered without granting premature trust");
            SetMode(Mode.Play);
            SmokeApproach("photo",new Vector3(-18,0,-9));
            SmokeCheck(!conversationTarget,"Evidence panel does not keep an NPC close-up");
            SmokeCheck(state.Has("photo"),"Photograph collected"); SetMode(Mode.Play);
            SmokeApproach("ledger",new Vector3(10.8f,0,-3));
            SmokeCheck(state.Has("ledger"),"Ledger collected"); SetMode(Mode.Play);
            SmokeApproach("tape",new Vector3(-10,0,2.3f));
            SmokeCheck(state.Has("tape"),"Recording collected"); SetMode(Mode.Play);
            SmokeApproach("panel",new Vector3(9.3f,0,5.9f));
            SmokeCheck(state.Has("panel"),"Bypass collected"); SetMode(Mode.Play);
            SmokeApproach("meera",new Vector3(-8,0,-6.5f)); SmokeChoose(0);
            SmokeCheck(state.meeraTrust && state.keycard,"Returning evidence earns trust and keycard"); SetMode(Mode.Play);
            SmokeApproach("dev",new Vector3(3,0,-14)); SmokeChoose(1);
            SmokeCheck(state.devChallenged,"Recording unlocks confrontation with handler"); SetMode(Mode.Play);
            SmokeApproach("gate",new Vector3(0,0,7.4f));
            SmokeCheck(state.gateOpen && !gate.activeSelf,"Gate opens and collision is removed");
            SmokeApproach("sethu",new Vector3(0,0,14.6f)); SmokeChoose(0);
            SmokeCheck(state.guardResolved && state.health==100,"Recording resolves enforcer without damage"); SetMode(Mode.Play);
            player.Teleport(new Vector3(0,.1f,23)); player.yaw=0;
            yield return Shot("03-warehouse");
            var weather=FindAnyObjectByType<HarbourWeather>();
            SmokeCheck(weather && !weather.GetComponent<MeshRenderer>().enabled,"Rain is hidden beneath the warehouse roof");
            SetMode(Mode.Journal); yield return Shot("04-journal"); SetMode(Mode.Play);
            SmokeApproach("archive",new Vector3(0,0,26.4f));
            SmokeCheck(choices[0].enabled && choices[1].enabled && choices[2].enabled,"All endings available after complete trusted path");
            yield return Shot("05-final-choice");
            SetMode(Mode.Play); Save();
            SmokeCheck(File.Exists(SavePath),"Save file written to isolated test slot");
            state=new CaseState(); Load();
            SmokeCheck(state.CanPublish && state.CanDisappear && state.gateOpen && state.guardResolved && state.evidence.Count==4,"Save/load restores complete investigation");
            Interact("archive"); SmokeChoose(0);
            SmokeCheck(mode==Mode.Ending && endingTitle=="DAYBREAK","Daybreak ending resolves");
            yield return Shot("06-daybreak");
            SetMode(Mode.Play); Interact("archive"); SmokeChoose(1);
            SmokeCheck(mode==Mode.Ending && endingTitle=="GHOST PROTOCOL","Ghost Protocol ending resolves");

            Restart();
            SmokeApproach("meera",new Vector3(-8,0,-6.5f)); SmokeChoose(1);
            SmokeCheck(state.threatened && state.keycard && !state.CanPublish && !state.CanDisappear,"Coercion gives access but closes protected endings");
            SetMode(Mode.Play);
            SmokeApproach("gate",new Vector3(0,0,7.4f));
            player.Teleport(new Vector3(0,.1f,15.2f)); player.visual.rotation=Quaternion.identity;
            enforcer.transform.position=new Vector3(0,0,17); Physics.SyncTransforms();
            for(int i=0;i<4;i++) Strike();
            SmokeCheck(state.guardResolved && state.guardHealth==0,"Four valid strikes incapacitate enforcer");
            SmokeApproach("archive",new Vector3(0,0,26.4f));
            SmokeCheck(!choices[0].enabled && !choices[1].enabled && choices[2].enabled,"Only Official Story available on coercive path");
            SmokeChoose(2);
            SmokeCheck(mode==Mode.Ending && endingTitle=="THE OFFICIAL STORY","Official Story ending resolves");

            Restart();
            SmokeApproach("panel",new Vector3(9.3f,0,5.9f)); SetMode(Mode.Play);
            SmokeApproach("gate",new Vector3(0,0,7.4f));
            SmokeCheck(state.gateOpen && !state.keycard,"Service bypass grants independent warehouse access");
            player.Teleport(new Vector3(0,.1f,15.3f));
            enforcer.transform.position=new Vector3(0,0,17); Physics.SyncTransforms();
            float before=state.health;
            yield return new WaitForSeconds(1.2f);
            SmokeCheck(state.health<before,"Enforcer windup deals damage when player stays in range");
            Damage(100); SmokeCheck(mode==Mode.Defeat,"Zero health enters defeat state");
            RetryEncounter();
            SmokeCheck(mode==Mode.Play && state.health==100 && state.guardHealth==100 && player.transform.position.z==12,"Retry restores encounter at safe entrance");
            SmokeCheck(smokeErrors==0,"No runtime errors logged");
        }
    }
}
