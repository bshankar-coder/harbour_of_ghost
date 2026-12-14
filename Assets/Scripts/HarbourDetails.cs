using System.Collections.Generic;
using UnityEngine;

namespace Harbour {
    public static class HarbourDetails {
        public static void Water(Transform root) {
            const int cells=64;
            var vertices=new Vector3[(cells+1)*(cells+1)];
            var normals=new Vector3[vertices.Length]; var tangents=new Vector4[vertices.Length];
            var uv=new Vector2[vertices.Length]; var triangles=new List<int>();
            for(int z=0;z<=cells;z++) for(int x=0;x<=cells;x++) {
                int i=z*(cells+1)+x;
                vertices[i]=new Vector3(22.5f+x*1.2f,-.58f,-50+z*2);
                normals[i]=Vector3.up; tangents[i]=new Vector4(1,0,0,-1); uv[i]=new Vector2(x,z);
                if(x<cells && z<cells) {
                    int n=i+cells+1; triangles.AddRange(new[]{i,n,i+1,i+1,n,n+1});
                }
            }
            var mesh=new Mesh{name="Harbour wave grid"}; mesh.vertices=vertices; mesh.normals=normals;
            mesh.tangents=tangents; mesh.uv=uv; mesh.SetTriangles(triangles,0); mesh.RecalculateBounds();
            var water=new GameObject("Animated coastal water"); water.transform.SetParent(root,false);
            water.AddComponent<MeshFilter>().sharedMesh=mesh;
            water.AddComponent<MeshRenderer>().sharedMaterial=new Material(Shader.Find("Harbour/Water"));
        }

        public static void Dress(Transform root,Material concrete,Material metal,Material dark,Material wood,Material glass) {
            // Quay edge and service details provide scale without closing any routes.
            Cube(root,"Quay coping",new Vector3(22,-.04f,3),new Vector3(.85f,.35f,63),concrete);
            foreach(float z in new[]{-20f,-10f,1f,12f,24f}) {
                Cylinder(root,"Quay rubber fender",new Vector3(22.5f,-.32f,z),new Vector3(.55f,.55f,.55f),dark,Quaternion.Euler(0,0,90));
            }
            foreach(var building in new[]{
                new Vector4(-16,3,-19,0),new Vector4(17,3.5f,-16,1),new Vector4(-17,2.5f,1,2),new Vector4(-17,5,26,3)}) {
                Vector3 p=new Vector3(building.x,building.y,building.z);
                Vector3 size=building.w==0?new Vector3(9,6,10):building.w==1?new Vector3(6,7,11):building.w==2?new Vector3(8,5,11):new Vector3(8,10,13);
                Facade(root,p,size,concrete,metal,dark,glass);
            }
            // Repair-shop awning and air-conditioning unit remain on the wall side of the alley.
            Cube(root,"Repair shop awning",new Vector3(-12.5f,3.25f,1),new Vector3(1.0f,.09f,4.5f),metal);
            Cube(root,"External AC cabinet",new Vector3(-12.6f,4.15f,-2),new Vector3(.75f,.65f,1.1f),concrete);
            Cylinder(root,"AC fan grille",new Vector3(-12.20f,4.15f,-2),new Vector3(.51f,.025f,.51f),dark,Quaternion.Euler(0,0,90));
            for(int i=0;i<7;i++) Cube(root,"AC grille slat",new Vector3(-12.16f,3.94f+i*.065f,-2),new Vector3(.015f,.014f,.48f),metal);
            // Pallets and fishing baskets sit along walls, away from clue approaches.
            foreach(Vector3 p in new[]{new Vector3(18,0,30),new Vector3(-19.5f,0,-11)}) {
                for(int i=0;i<5;i++) Cube(root,"Timber pallet plank",p+new Vector3(-.5f+i*.25f,.17f,0),new Vector3(.19f,.08f,1),wood);
                foreach(float x in new[]{-.43f,.43f}) Cube(root,"Pallet runner",p+new Vector3(x,.07f,0),new Vector3(.12f,.14f,1),wood);
            }
            // A properly legged terminal desk replaces the solid archive pedestal.
            var desk=GameObject.Find("Archive desk");
            if(desk) {
                desk.transform.localScale=new Vector3(3,.10f,1);
                foreach(float x in new[]{-1.35f,1.35f}) foreach(float z in new[]{28.65f,29.35f})
                    Cube(root,"Desk steel leg",new Vector3(x,.40f,z),new Vector3(.065f,.8f,.065f),dark);
            }
            Cube(root,"Monitor casing",new Vector3(0,1.7f,29.08f),new Vector3(1.23f,.76f,.16f),dark);
            Cube(root,"Monitor neck",new Vector3(0,1.22f,29.08f),new Vector3(.09f,.6f,.08f),metal);
            Cube(root,"Monitor foot",new Vector3(0,.94f,29.04f),new Vector3(.5f,.045f,.3f),dark);
            Cube(root,"Archive keyboard",new Vector3(0,.94f,28.7f),new Vector3(.65f,.045f,.22f),dark);
            for(int row=0;row<3;row++) for(int col=0;col<12;col++)
                Cube(root,"Keyboard key",new Vector3(-.28f+col*.05f,.97f,28.63f+row*.055f),new Vector3(.04f,.012f,.04f),metal);
            Cube(root,"Archive tower",new Vector3(1.05f,1.15f,29.1f),new Vector3(.35f,.5f,.55f),dark);
        }

        static void Facade(Transform root,Vector3 p,Vector3 size,Material concrete,Material metal,Material dark,Material glass) {
            foreach(float x in new[]{-size.x/2+.12f,size.x/2-.12f}) {
                Cube(root,"Concrete corner pier",p+new Vector3(x,0,-size.z/2-.06f),new Vector3(.28f,size.y,.16f),concrete);
                Cylinder(root,"Rain downpipe",p+new Vector3(x,.05f,size.z/2+.12f),new Vector3(.1f,size.y/2,.1f),metal,Quaternion.identity);
            }
            float face=p.z-size.z/2-.10f;
            // Existing front windows receive sills and structural mullions.
            for(float x=-size.x/2+1;x<size.x/2;x+=2.1f) {
                Cube(root,"Window sill",new Vector3(p.x+x,p.y+.3f,face),new Vector3(1.1f,.12f,.24f),concrete);
                Cube(root,"Window mullion",new Vector3(p.x+x,p.y+1,face-.025f),new Vector3(.045f,1.3f,.045f),metal);
            }
            float side=p.x+size.x/2+.035f;
            for(float z=-size.z/2+1.6f;z<size.z/2-1;z+=2.8f) {
                Cube(root,"Side window reveal",new Vector3(side,p.y+1,p.z+z),new Vector3(.07f,1.5f,1.15f),dark);
                Cube(root,"Side glass pane",new Vector3(side+.045f,p.y+1,p.z+z),new Vector3(.02f,1.22f,.92f),glass);
                Cube(root,"Side window sill",new Vector3(side+.07f,p.y+.23f,p.z+z),new Vector3(.22f,.12f,1.3f),concrete);
                Cube(root,"Side window crossbar",new Vector3(side+.065f,p.y+1,p.z+z),new Vector3(.025f,.045f,1.05f),metal);
            }
            Cube(root,"Roof parapet front",new Vector3(p.x,p.y+size.y/2+.25f,p.z-size.z/2),new Vector3(size.x,.5f,.18f),concrete);
            Cube(root,"Roof parapet rear",new Vector3(p.x,p.y+size.y/2+.25f,p.z+size.z/2),new Vector3(size.x,.5f,.18f),concrete);
            Cylinder(root,"Rooftop water tank",p+new Vector3(-1,size.y/2+.7f,1),new Vector3(1.4f,.65f,1.4f),dark,Quaternion.identity);
            Cylinder(root,"Tank lid",p+new Vector3(-1,size.y/2+1.38f,1),new Vector3(1.48f,.045f,1.48f),metal,Quaternion.identity);
        }

        public static void Evidence(Transform root,string id,Material paper,Material dark,Material metal) {
            root.GetComponent<Renderer>().enabled=false;
            root.localScale=Vector3.one;
            root.GetComponent<BoxCollider>().size=new Vector3(.38f,.06f,.27f);
            if(id=="tape") {
                Cube(root,"Cassette recorder body",Vector3.zero,new Vector3(.38f,.065f,.27f),dark,true);
                Cube(root,"Tape window",new Vector3(0,.038f,.025f),new Vector3(.27f,.012f,.13f),metal,true);
                foreach(float x in new[]{-.075f,.075f}) Cylinder(root,"Tape reel",new Vector3(x,.05f,.025f),new Vector3(.045f,.008f,.045f),dark,Quaternion.identity,true);
                for(int i=0;i<5;i++) Cube(root,"Recorder key",new Vector3(-.12f+i*.06f,.044f,-.09f),new Vector3(.043f,.02f,.035f),metal,true);
            } else {
                Cube(root,id=="ledger"?"Ledger cover":"Evidence paper",Vector3.zero,new Vector3(.38f,.025f,.27f),id=="ledger"?dark:paper,true);
                Cube(root,"Paper surface",new Vector3(.005f,.02f,0),new Vector3(.34f,.012f,.24f),paper,true);
                for(int row=0;row<6;row++) Cube(root,"Printed evidence line",new Vector3(.015f,.028f,-.085f+row*.033f),new Vector3(.25f,.002f,.003f),dark,true);
                if(id=="ledger") Cube(root,"Book spine",new Vector3(-.18f,0,0),new Vector3(.022f,.055f,.27f),metal,true);
            }
        }

        static void Cube(Transform parent,string name,Vector3 p,Vector3 scale,Material material,bool local=false) {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.SetParent(parent,false);
            if(local) go.transform.localPosition=p; else go.transform.position=p;
            go.transform.localScale=scale; go.GetComponent<Renderer>().sharedMaterial=material;
            // Dressing uses the original building/ground colliders; it cannot snag the camera or player.
            Object.Destroy(go.GetComponent<Collider>());
        }
        static void Cylinder(Transform parent,string name,Vector3 p,Vector3 scale,Material material,Quaternion rotation,bool local=false) {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name=name; go.transform.SetParent(parent,false);
            if(local) go.transform.localPosition=p; else go.transform.position=p;
            go.transform.localRotation=rotation; go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=material; Object.Destroy(go.GetComponent<Collider>());
        }
    }
}
