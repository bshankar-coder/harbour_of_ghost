using UnityEngine;
using UnityEngine.Rendering;

namespace Harbour {
    public static class HarbourWorld {
        static Material asphalt, concrete, metal, rust, teal, timber, black, skin, amber, blue, glass;
        static Transform root;
        static HarbourGame game;
        static Font worldFont;
        static Material worldText;
        public static void Build(HarbourGame g) {
            game=g; root=new GameObject("Daya Harbour / Midnight").transform;
            Random.InitState(83);
            asphalt=HarbourArt.Surface("Asphalt");
            concrete=HarbourArt.Surface("Concrete");
            metal=HarbourArt.Surface("Steel");
            if(!asphalt || !concrete || !metal) throw new System.InvalidOperationException("Missing harbour surface materials. Rebuild environment art first.");
            rust=Surface("Oxide",new Color(.28f,.12f,.065f),.25f,true);
            teal=Surface("Harbour teal",new Color(.055f,.22f,.22f),.45f);
            timber=Surface("Shipping timber",new Color(.27f,.2f,.12f),.1f,true);
            black=Surface("Charcoal",new Color(.035f,.045f,.055f),.2f);
            skin=Surface("Skin",new Color(.38f,.23f,.16f),.2f);
            amber=Surface("Amber lamps",new Color(.85f,.48f,.15f),.5f,false,true);
            blue=Surface("Teal lamps",new Color(.1f,.55f,.61f),.5f,false,true);
            glass=Surface("Cold glass",new Color(.1f,.2f,.23f),.85f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.045f,.075f,.105f);
            RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.016f;
            RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.27f,.34f,.43f);
            RenderSettings.reflectionIntensity=.4f;
            var moon=new GameObject("Moonlight"); moon.transform.rotation=Quaternion.Euler(48,-35,0);
            var sun=moon.AddComponent<Light>(); sun.type=LightType.Directional; sun.color=new Color(.52f,.67f,.85f); sun.intensity=.85f; sun.shadows=LightShadows.Soft;

            Box("Harbour road",new Vector3(0,-.22f,3),new Vector3(45,.4f,64),asphalt);
            Box("West boundary",new Vector3(-22,2,3),new Vector3(.5f,4,64),concrete);
            Box("South checkpoint",new Vector3(0,1.3f,-28),new Vector3(45,2.6f,.5f),concrete);
            Box("North seawall",new Vector3(0,1.2f,34),new Vector3(45,2.4f,1),concrete);
            Box("Sea",new Vector3(45,-.65f,4),new Vector3(45,.2f,100),Surface("Sea at night",new Color(.025f,.09f,.115f),.92f));
            for(int i=-27;i<34;i+=4) {
                Box("Quayside post",new Vector3(21.5f,.7f,i),new Vector3(.12f,1.4f,.12f),metal);
                Box("Quayside rail",new Vector3(21.5f,1.15f,i+2),new Vector3(.12f,.09f,4),metal);
                Box("Quayside rail",new Vector3(21.5f,.5f,i+2),new Vector3(.12f,.09f,4),metal);
            }
            for(int z=-24;z<9;z+=4) Box("Faded road marking",new Vector3(1,.005f,z),new Vector3(.12f,.012f,1.7f),SurfaceCachedPaint());
            for(int z=-22;z<=30;z+=13) Lamp(new Vector3(11,0,z),new Color(1,.64f,.31f));
            Lamp(new Vector3(-13,0,-11),new Color(.3f,.73f,.81f));
            Lamp(new Vector3(-14,0,8),new Color(1,.65f,.3f));

            Building("Customs house",new Vector3(-16,3,-19),new Vector3(9,6,10),concrete);
            Sign("DAYA  /  CUSTOMS",new Vector3(-15.8f,3.8f,-24.08f),.19f,new Color(.68f,.85f,.86f));
            Building("Closed repair shop",new Vector3(-17,2.5f,1),new Vector3(8,5,11),teal);
            for(int i=0;i<13;i++) Box("Shutter",new Vector3(-12.97f,.2f+i*.23f,1),new Vector3(.05f,.12f,4),metal);
            Building("Distant block",new Vector3(-17,5,26),new Vector3(8,10,13),concrete);
            Building("Harbour office",new Vector3(17,3.5f,-16),new Vector3(6,7,11),concrete);
            Sign("NO ENTRY  /  PORT AUTHORITY",new Vector3(16.8f,3,-21.6f),.1f,new Color(.9f,.67f,.32f));
            Sign("03",new Vector3(-7.8f,2.2f,9.64f),.55f,new Color(.81f,.64f,.35f));

            // Warehouse shell: the only opening is the working gate.
            Box("Warehouse west wall",new Vector3(-8,2.7f,22),new Vector3(.5f,5.4f,24),metal);
            Box("Warehouse east wall",new Vector3(8,2.7f,22),new Vector3(.5f,5.4f,24),metal);
            Box("Warehouse rear",new Vector3(0,2.7f,33),new Vector3(16,5.4f,.5f),metal);
            Box("Warehouse front left",new Vector3(-6,2.7f,10),new Vector3(4,5.4f,.5f),metal);
            Box("Warehouse front right",new Vector3(6,2.7f,10),new Vector3(4,5.4f,.5f),metal);
            Box("Warehouse lintel",new Vector3(0,4.9f,10),new Vector3(8,1,.5f),metal);
            game.gate=Box("Motorized gate",new Vector3(0,2,10),new Vector3(8,4,.35f),rust);
            for(int z=12;z<34;z+=4) {
                Box("Roof truss",new Vector3(0,5.4f,z),new Vector3(16,.18f,.18f),metal);
                Box("Roof spine",new Vector3(0,5.6f,z),new Vector3(.15f,.15f,4),metal);
            }
            Sign("WAREHOUSE 03",new Vector3(-3.5f,4.85f,9.7f),.18f,new Color(.7f,.83f,.81f));
            Point(new Vector3(0,4,17),new Color(.35f,.68f,.72f),3,15);
            Point(new Vector3(1,3.5f,28),new Color(1,.65f,.3f),3,12);
            Point(new Vector3(0,3,7),new Color(.3f,.8f,.8f),2,12);

            Container(new Vector3(15,0,3),8,teal);
            Container(new Vector3(16,0,18),9,rust);
            Container(new Vector3(-17,0,14),7,metal);
            for(int i=0;i<9;i++) {
                Vector3 p=new Vector3(12+(i%3)*1.6f,.65f,-6+(i/3)*1.6f);
                Crate(p);
            }
            Crate(new Vector3(-6,.65f,25)); Crate(new Vector3(-5,.65f,27)); Crate(new Vector3(5,.65f,20));
            for(int i=0;i<4;i++) {
                HarbourArt.Prop("Drum",root,new Vector3(-10,0,16+i*1.5f),new Vector3(.8f,1.2f,.8f),i*71);
            }
            // Lamps, cables, pipes, bollards, and puddles provide scale without outside assets.
            for(int z=-23;z<30;z+=6) {
                Box("Drain",new Vector3(10,.012f,z),new Vector3(.8f,.025f,1.2f),black);
                for(int i=0;i<5;i++) Box("Drain grille",new Vector3(10,.032f,z-.45f+i*.23f),new Vector3(.85f,.015f,.055f),metal);
            }
            for(int i=0;i<20;i++) {
                var p=new Vector3(Random.Range(-11f,19f),.008f,Random.Range(-25f,31f));
                var puddle=Primitive(PrimitiveType.Cylinder,"Rainwater",p,new Vector3(Random.Range(.4f,2.2f),.004f,Random.Range(.5f,2.3f)),glass);
                Object.Destroy(puddle.GetComponent<Collider>());
            }
            for(int i=0;i<5;i++) {
                Box("Overhead cable",new Vector3(0,7.5f+i*.08f,-8+i*.17f),new Vector3(43,.025f,.025f),black);
            }
            Vehicle(new Vector3(7,0,-17));
            Box("Courtyard bench",new Vector3(-8,.55f,-8),new Vector3(3,.18f,.75f),timber);
            Box("Bench leg",new Vector3(-9,.25f,-8),new Vector3(.15f,.5f,.65f),metal);
            Box("Bench leg",new Vector3(-7,.25f,-8),new Vector3(.15f,.5f,.65f),metal);
            Sign("DAYA HARBOUR\nRESTRICTED / NIGHT SHIFT",new Vector3(-3,2,-26.9f),.17f,new Color(.8f,.65f,.35f),Quaternion.Euler(0,180,0));

            var playerRoot=new GameObject("Arjun / investigator"); playerRoot.layer=2; playerRoot.transform.position=new Vector3(0,.15f,-19);
            var model=Person(playerRoot.transform,new Color(.14f,.17f,.19f));
            foreach(Transform child in playerRoot.GetComponentsInChildren<Transform>()) child.gameObject.layer=2;
            var cameraObject=new GameObject("Main Camera"); cameraObject.tag="MainCamera";
            var camera=cameraObject.AddComponent<Camera>(); camera.fieldOfView=62; camera.nearClipPlane=.08f; camera.farClipPlane=180;
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=RenderSettings.fogColor;
            camera.allowHDR=true; cameraObject.AddComponent<AudioListener>();
            game.player=playerRoot.AddComponent<ThirdPersonAgent>(); game.player.Configure(game,model,camera);
            camera.transform.position=new Vector3(19,12,-23); camera.transform.LookAt(new Vector3(0,1,8));

            NPC("meera","Speak with Meera",new Vector3(-8,0,-5),new Color(.25f,.32f,.26f));
            NPC("dev","Speak with Dev",new Vector3(5,0,-14),new Color(.16f,.2f,.25f));
            var sentry=NPC("sethu","Speak with Raghav",new Vector3(0,0,17),new Color(.34f,.15f,.11f));
            game.enforcer=sentry.AddComponent<Enforcer>(); game.enforcer.Setup(game,sentry.transform.GetChild(0));
            game.guardInterest=sentry.GetComponent<Interest>();

            Evidence("ledger",new Vector3(13,1.36f,-3),"Inspect shipping ledger");
            Box("Recorder shelf",new Vector3(-10,.7f,4.5f),new Vector3(1.2f,1.4f,.8f),metal);
            Evidence("tape",new Vector3(-10,1.44f,4.5f),"Listen to transfer recorder");
            Box("Abandoned suitcase",new Vector3(-18,.2f,-7),new Vector3(1.1f,.4f,.7f),black);
            Evidence("photo",new Vector3(-18,.45f,-7),"Inspect discarded photograph");
            Box("Service console",new Vector3(9.3f,.85f,8),new Vector3(.7f,1.7f,.6f),concrete);
            Evidence("panel",new Vector3(9.3f,1.75f,8),"Read maintenance diagram");
            InterestAt("gate","Open Warehouse 03",new Vector3(0,1,8.7f),3.1f);
            Box("Archive desk",new Vector3(0,.85f,29),new Vector3(3,1.7f,1),metal);
            Box("Archive screen",new Vector3(0,1.7f,29),new Vector3(1.1f,.65f,.12f),blue);
            InterestAt("archive","Access witness archive",new Vector3(0,2.1f,28.6f),2.8f);
            Sign("WITNESS ARCHIVE\nENCRYPTED / LOCAL ACCESS",new Vector3(-1.8f,2.4f,32.7f),.13f,new Color(.2f,.7f,.73f));
            HarbourArt.Dress(root,metal,black,amber);
            Ambient();
        }
        static Material paint;
        static Material SurfaceCachedPaint() { if(!paint) paint=Surface("Worn road paint",new Color(.58f,.49f,.27f),.15f); return paint; }
        static Material Surface(string name, Color color, float smooth, bool textured=false, bool glow=false) {
            var m=new Material(Shader.Find("Standard")); m.name=name; m.color=color; m.SetFloat("_Glossiness",smooth);
            m.SetFloat("_Metallic",smooth>.4f?.3f:0);
            if(textured) {
                var t=new Texture2D(128,128); t.name=name+" grain";
                var pixels=new Color[128*128];
                for(int y=0;y<128;y++) for(int x=0;x<128;x++) {
                    float v=Mathf.Lerp(.65f,1.15f,Random.value);
                    if(y%32==0 || x%64==0) v*=.7f;
                    pixels[y*128+x]=new Color(v,v,v,1);
                }
                t.SetPixels(pixels); t.Apply(); m.mainTexture=t; m.mainTextureScale=new Vector2(3,3);
            }
            if(glow) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*2); }
            return m;
        }
        static GameObject Primitive(PrimitiveType type,string name,Vector3 p,Vector3 scale,Material mat) {
            var o=GameObject.CreatePrimitive(type); o.name=name; o.transform.SetParent(root); o.transform.position=p; o.transform.localScale=scale;
            o.GetComponent<Renderer>().sharedMaterial=mat; return o;
        }
        static GameObject Box(string name,Vector3 p,Vector3 scale,Material mat) { return Primitive(PrimitiveType.Cube,name,p,scale,mat); }
        static void Building(string name,Vector3 p,Vector3 scale,Material mat) {
            Box(name,p,scale,mat); Box("Building cornice",p+Vector3.up*(scale.y*.5f),new Vector3(scale.x+.3f,.2f,scale.z+.3f),metal);
            for(float x=-scale.x/2+1;x<scale.x/2;x+=2.1f) {
                Box("Recessed window",p+new Vector3(x,1,-scale.z/2-.03f),new Vector3(.9f,1.3f,.05f),black);
                Box("Window light",p+new Vector3(x,1,-scale.z/2-.07f),new Vector3(.7f,.85f,.03f),Random.value>.55f?amber:glass);
            }
        }
        static void Container(Vector3 p,float length,Material mat) {
            Box("Freight container",p+new Vector3(0,1.4f,0),new Vector3(3,2.8f,length),mat);
            for(float z=-length/2;z<length/2;z+=.35f) {
                Box("Container rib",p+new Vector3(-1.53f,1.4f,z),new Vector3(.07f,2.7f,.07f),mat);
                Box("Container rib",p+new Vector3(1.53f,1.4f,z),new Vector3(.07f,2.7f,.07f),mat);
            }
            Sign("DAYA FREIGHT",p+new Vector3(-1.25f,2,-length/2-.03f),.13f,new Color(.65f,.68f,.6f));
            foreach(float x in new[]{-.76f,.76f}) {
                Box("Container door",p+new Vector3(x,1.4f,-length/2-.05f),new Vector3(1.42f,2.55f,.08f),metal);
                Box("Door locking bar",p+new Vector3(x,1.4f,-length/2-.12f),new Vector3(.045f,2.48f,.045f),black);
                Box("Door handle",p+new Vector3(x+.12f,1.1f,-length/2-.15f),new Vector3(.28f,.055f,.07f),metal);
            }
        }
        static void Crate(Vector3 p) {
            HarbourArt.Prop("Crate",root,p-Vector3.up*.65f,new Vector3(1.3f,.65f,.9f));
            HarbourArt.Prop("Crate",root,p,new Vector3(1.3f,.65f,.9f));
        }
        static void Vehicle(Vector3 p) {
            Box("Unmarked vehicle",p+Vector3.up*.7f,new Vector3(2,.65f,4.5f),black);
            Box("Vehicle cabin",p+new Vector3(0,1.3f,-.25f),new Vector3(1.8f,.8f,2.2f),black);
            Box("Windscreen",p+new Vector3(0,1.35f,.87f),new Vector3(1.6f,.55f,.03f),glass);
            foreach(float x in new[]{-.95f,.95f}) foreach(float z in new[]{-1.4f,1.4f}) {
                var wheel=Primitive(PrimitiveType.Cylinder,"Vehicle tyre",p+new Vector3(x,.42f,z),new Vector3(.8f,.16f,.8f),black);
                wheel.transform.rotation=Quaternion.Euler(0,0,90);
            }
            foreach(float x in new[]{-.7f,.7f}) Box("Tail lamp",p+new Vector3(x,.8f,-2.26f),new Vector3(.4f,.13f,.03f),amber);
        }
        static void Lamp(Vector3 p,Color color) {
            Box("Lamp post",p+Vector3.up*2.8f,new Vector3(.12f,5.6f,.12f),metal);
            Box("Lamp arm",p+new Vector3(-.6f,5.5f,0),new Vector3(1.3f,.12f,.12f),metal);
            Box("Luminaire",p+new Vector3(-1.2f,5.45f,0),new Vector3(.65f,.12f,.35f),amber);
            Point(p+new Vector3(-1.2f,5.2f,0),color,3.6f,14);
        }
        static void Point(Vector3 p,Color color,float intensity,float range) {
            var o=new GameObject("Practical light"); o.transform.SetParent(root); o.transform.position=p;
            var l=o.AddComponent<Light>(); l.type=LightType.Point; l.color=color; l.intensity=intensity; l.range=range;
        }
        public static Transform Person(Transform parent,Color coat) {
            var model=new GameObject("Character model").transform; model.SetParent(parent,false);
            Material cloth=Surface("Clothing",coat,.15f);
            Part(model,"Torso",new Vector3(0,1.13f,0),new Vector3(.53f,.34f,.31f),cloth,PrimitiveType.Capsule);
            Part(model,"Head",new Vector3(0,1.68f,0),new Vector3(.28f,.34f,.29f),skin,PrimitiveType.Sphere);
            Part(model,"Hair",new Vector3(0,1.82f,-.015f),new Vector3(.29f,.13f,.3f),black,PrimitiveType.Sphere);
            Part(model,"LeftArm",new Vector3(-.34f,1.05f,0),new Vector3(.16f,.63f,.18f),cloth,PrimitiveType.Cube);
            Part(model,"RightArm",new Vector3(.34f,1.05f,0),new Vector3(.16f,.63f,.18f),cloth,PrimitiveType.Cube);
            Part(model,"LeftLeg",new Vector3(-.16f,.39f,0),new Vector3(.2f,.75f,.23f),black,PrimitiveType.Cube);
            Part(model,"RightLeg",new Vector3(.16f,.39f,0),new Vector3(.2f,.75f,.23f),black,PrimitiveType.Cube);
            return model;
        }
        static void Part(Transform parent,string name,Vector3 p,Vector3 scale,Material mat,PrimitiveType type) {
            var o=Primitive(type,name,Vector3.zero,scale,mat); o.transform.SetParent(parent,false); o.transform.localPosition=p;
            Object.Destroy(o.GetComponent<Collider>());
        }
        static GameObject NPC(string id,string caption,Vector3 p,Color color) {
            var o=new GameObject(caption); o.transform.SetParent(root); o.transform.position=p;
            Person(o.transform,color);
            var c=o.AddComponent<CapsuleCollider>(); c.center=Vector3.up*.9f; c.height=1.8f; c.radius=.33f;
            var interest=o.AddComponent<Interest>(); interest.id=id; interest.caption=caption; game.interests.Add(interest);
            return o;
        }
        static void Evidence(string id,Vector3 p,string caption) {
            var o=Box(caption,p,new Vector3(.38f,.06f,.27f),id=="photo"?timber:blue);
            var interest=o.AddComponent<Interest>(); interest.id=id; interest.caption=caption; interest.radius=2.6f;
            game.interests.Add(interest);
            var marker=Primitive(PrimitiveType.Sphere,"Evidence light",p+Vector3.up*.45f,Vector3.one*.07f,amber);
            Object.Destroy(marker.GetComponent<Collider>()); interest.marker=marker.transform;
        }
        static void InterestAt(string id,string caption,Vector3 p,float radius) {
            var o=new GameObject(caption); o.transform.SetParent(root); o.transform.position=p;
            var interest=o.AddComponent<Interest>(); interest.id=id; interest.caption=caption; interest.radius=radius; game.interests.Add(interest);
        }
        static void Sign(string text,Vector3 p,float size,Color color,Quaternion? rotation=null) {
            if(!worldText) {
                worldFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                worldText=new Material(Shader.Find("Harbour/WorldText"));
                worldText.mainTexture=worldFont.material.mainTexture;
                Font.textureRebuilt+=UpdateFontAtlas;
            }
            var o=new GameObject(text); o.transform.SetParent(root); o.transform.position=p; o.transform.rotation=rotation??Quaternion.identity;
            var t=o.AddComponent<TextMesh>(); t.font=worldFont; t.text=text; t.characterSize=size; t.fontSize=56; t.color=color;
            o.GetComponent<Renderer>().sharedMaterial=worldText;
        }
        static void UpdateFontAtlas(Font font) { if(font==worldFont && worldText) worldText.mainTexture=font.material.mainTexture; }
        static void Ambient() {
            int rate=22050, count=rate*8; var samples=new float[count]; float low=0;
            for(int i=0;i<count;i++) {
                low=Mathf.Lerp(low,Random.Range(-1f,1f),.025f);
                float swell=.6f+.25f*Mathf.Sin(i/(float)rate*Mathf.PI*.5f);
                samples[i]=low*swell*.16f + Mathf.Sin(i*2*Mathf.PI*55/rate)*.005f;
            }
            var clip=AudioClip.Create("Night harbour wind",count,1,rate,false); clip.SetData(samples,0);
            var source=root.gameObject.AddComponent<AudioSource>(); source.clip=clip; source.loop=true; source.volume=.5f; source.Play();
        }
    }
}
