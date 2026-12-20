using UnityEngine;
using static UnityEngine.PrimitiveType;

namespace RuneSmash {
public partial class Diorama {
    // L-shaped quay. There is a direct shooting lane to the west lookout
    // across the forecourt and a completely open approach from the docks.
    void Harbor(){
        Decor("Lagoon",Cube,Vector3.down*.29f,new Vector3(44,.30f,44),"158AA3",true);
        void Quay(float x,float z,float w,float d){
            Decor("Quay",Cube,new Vector3(x,-.18f,z),new Vector3(w,.36f,d),"D5B37C",true);
            Prop("Coping",x,.016f,z-d/2+.23f,w,.035f,.46f,"FFE1A3");
            Prop("Sea edge",x+w/2-.22f,.02f,z,.44f,.04f,d,"F7D39C");
        }
        Quay(-10,3,24,38);
        Quay(11,15,18,14);
        Quay(5,1,6,8);
        for(int i=0;i<11;i++){
            Prop("Quay pavers",-5,.019f,-14.8f+i*3.38f,3.36f,.04f,3.27f,i%2==0?"CE9864":"C18C56");
            Prop("Pier board",2.33f+i*.49f,.048f,1,.46f,.1f,7.5f,i%2==0?"B16A43":"975434");
        }
        for(int i=0;i<3;i++){
            float x=6.4f+4.5f*i;
            for(int j=0;j<(i==0?6:11);j++)
                Decor("Jetty",Cube,new Vector3(x,-.025f,7.72f-j*.6f),new Vector3(2.46f,.17f,.57f),j%2==0?"C6844D":"9C5135",true);
            foreach(int sign in new[]{-1,1})for(int k=0;k<(i==0?2:3);k++)
                Prop("Bollard",x+sign*1.16f,.17f,7.75f-k*3,.32f,.48f,.32f,"663E31",Cylinder);
        }
        for(int i=0;i<50;i++){
            float z=-21+i*7%27,x=3+(i*13%19);
            if(x<8&&z>-4)continue;
            Prop("Foam",x,-.126f,z,i%3*.39f+.52f,.03f,.12f,i%2==0?"96EDE4":"4CBCC5");
        }
        for(int i=0;i<11;i++)
            Prop("Wake",-20+i*2,-.124f,-18-i%3,1.24f,.036f,.18f,"80DACE");
        // Short seawalls and a tall breakwater, no enclosed central courtyard.
        Tower(-15,-5.5f,4.3f,"176B78");
        Rampart(-6.25f,-5.5f,14.35f,6);
        Rampart(-15,2.25f,12.35f,4,true);
        Rampart(-3.3f,9.1f,16,3);
        Tower(-12.88f,9.1f,6.4f,"265E77");
        for(int i=0;i<4;i++)Cottage(-16+i*5,16,2.4f+(i%2)*1.4f,i%2==0?"DB5730":"22878B");
        for(int i=0;i<3;i++){
            Cottage(-19,-10+i*8.5f,2.9f+i*.3f,i==1?"E49F2C":"C35632");
            Tree(-20,-14+i*8.5f,1,0);
        }
        Lighthouse(14,13);
        Sailboat(13,-6,1.14f,"E34E30");
        Sailboat(4.9f,-15,.75f,"F1B22D");
        for(int i=0;i<3;i++){
            Cargo(-12+i*1.64f,-11);
            Cargo(7.1f+i*1.69f,10);
        }
        Cargo(-12,-12.65f);Cargo(-13.7f,-11);
    }
    void Cargo(float x,float z){
        var crate=Box(new Vector3(x,.78f,z),Vector3.one*1.54f,"B8733A");
        foreach(int sign in new[]{-1,1}){
            Trim(crate,sign*.59f,.78f,0,.15f,1.6f,1.59f,"734031");
            Trim(crate,0,.78f+sign*.59f,-.79f,1.58f,.13f,.075f,"EDAD54");
            Trim(crate,0,.78f,.79f*sign,1.76f,.16f,.075f,"F4B861").Rotate(0,0,41);
        }
    }
    void Lighthouse(float x,float z){
        Block below=null;
        for(int i=0;i<5;i++){
            float width=4.8f-i*.47f;
            var t=Decor("Beacon",Cylinder,new Vector3(x,1.01f+2.02f*i,z),new Vector3(width,1.01f,width),i%2==0?"FFF1C5":"D6452A",true);
            var old=t.GetComponent<Collider>();old.enabled=false;Destroy(old);
            var col=t.gameObject.AddComponent<MeshCollider>();col.sharedMesh=t.GetComponent<MeshFilter>().sharedMesh;col.convex=true;
            var b=t.gameObject.AddComponent<Block>();blocks.Add(b);b.mass=5;b.support=below;
            Trim(b,0,1+2.02f*i,-width*.5f,.51f,.95f,.09f,"294457");
            below=b;
        }
        var gallery=Box(new Vector3(x,10.44f,z),new Vector3(4.36f,.68f,4.36f),"224051",below);
        var lantern=Box(new Vector3(x,11.88f,z),new Vector3(2.68f,2.2f,2.68f),"FFF6A1",gallery);
        foreach(int s in new[]{-1,1})foreach(int j in new[]{-1,1})
            Trim(lantern,s*1.33f,11.88f,j*1.33f,.18f,2.22f,.18f,"3B4145");
        Roof(x,12.98f,z,3.65f,2.18f,"C43A21",lantern);
    }
    void Sailboat(float x,float z,float s,string cloth){
        var hull=Box(new Vector3(x,.54f*s,z),new Vector3(7*s,1.27f*s,2.86f*s),"793B25");
        Trim(hull,0,1.1f*s,0,7.28f*s,.32f*s,3*s,"F8BC54");
        for(int j=-2;j<=2;j++)
            Trim(hull,j*1.2f*s,.57f*s,-1.43f*s,.46f*s,.46f*s,.08f,"3A2420");
        var mast=Box(new Vector3(x,4.77f*s,z),new Vector3(.25f*s,7.18f*s,.26f*s),"5A3928",hull);
        foreach(int side in new[]{-1,1}){
            float height=side<0?6:4.7f;
            var sail=Box(new Vector3(x+side*1.98f*s,(1.89f+height*.5f)*s,z),
                new Vector3(3.5f*s,height*s,.19f*s),side>0?cloth:"FFF3CC",mast);
            Taper(sail,.045f,1,-side*.4775f);
            if(side<0){
                foreach(int face in new[]{-1,1})
                    Trim(sail,.4f*s,2.95f*s,face*.104f*s,2.65f*s,.5f*s,.04f*s,cloth);
            }
        }
        Pennant(mast,8.36f*s,cloth);
    }
}
}
