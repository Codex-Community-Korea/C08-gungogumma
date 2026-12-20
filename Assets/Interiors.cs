using UnityEngine;

namespace RuneSmash {
public partial class Diorama {
    // Separate front panels, floors and interior fixtures leave an actual cavity.
    // The rear bearing wall carries the next storey; the entry can be broken open separately.
    Block Room(float x,float floor,float z,float w,float d,float h,Block slab,string type){
        const float t=.22f;
        float y=floor+h*.5f,front=z-(d-t)*.5f;
        var back=Box(new Vector3(x,y,z+(d-t)*.5f),new Vector3(w,h,t),"D49D63",slab);
        back.name=type+" rear";
        foreach(int side in new[]{-1,1}){
            float sx=x+side*(w-t)*.5f;
            var sideWall=Box(new Vector3(sx,y,z),new Vector3(t,h,d-2*t),"F2CA8C",slab);
            sideWall.name=type+" side";
            Trim(sideWall,0,y,0,.27f,h*.53f,.6f,"754129");
            Trim(sideWall,0,y,0,.31f,h*.39f,.35f,"FFBB47");
            float opening=w*.37f,span=(w-opening)*.5f;
            var panel=Box(new Vector3(x+side*(w-span)*.5f,y,front),new Vector3(span,h,t),"F7D398",slab);
            panel.name=type+" front";
            Trim(panel,side*(span*.5f-.09f),y,0,.18f,h,.32f,"713721");
            if(span>1){
                Trim(panel,0,y,-.13f,.73f,h*.5f,.1f,"633825");
                Trim(panel,0,y,-.19f,.54f,h*.41f,.08f,"FFC54A");
                Trim(panel,0,y,-.25f,.08f,h*.45f,.05f,"733B23");
                Trim(panel,0,y,-.25f,.6f,.09f,.05f,"733B23");
            }
            if(type=="Keep"){
                Trim(panel,0,y+.66f,-.26f,span*.81f,.14f,.35f,"743F28");
                Trim(panel,0,y+.79f,-.28f,span*.68f,.12f,.32f,"E8B34D");
            }
        }
        var lintel=Box(new Vector3(x,floor+h-.17f,front),new Vector3(w*.37f,.34f,t),"8C4B2C",back);
        Trim(lintel,0,floor+h-.16f,-.1f,w*.37f,.08f,.21f,"EDAB3B");
        if(type=="Keep"||type=="Study"){
            float scale=Mathf.Min(w/4,h/2);
            var shelf=Box(new Vector3(x-w*.21f,floor+.65f*scale,z+d*.3f),new Vector3(1.42f*scale,1.3f*scale,.31f*scale),"794528",slab);
            string[] books={"AB3C28","D9AC43","247C72","3B5F8C"};
            for(int layer=0;layer<2;layer++){
                float cy=floor+(.32f+.59f*layer)*scale;
                for(int k=0;k<6;k++)Trim(shelf,(k-2.5f)*.196f*scale,cy,-.19f*scale,.163f*scale,.44f*scale,.16f*scale,books[(layer+k)%4]);
                Trim(shelf,0,cy-.25f*scale,-.1f*scale,1.49f*scale,.07f*scale,.38f*scale,"AB6430");
            }
            var desk=Box(new Vector3(x,floor+.59f*scale,z-.24f),new Vector3(1.74f*scale,.18f*scale,.71f*scale),"8B4826",slab);
            foreach(int sign in new[]{1,-1})Trim(desk,sign*.69f*scale,floor+.26f*scale,0,.13f*scale,.55f*scale,.53f*scale,"6E341E");
            Trim(desk,0,floor+.705f*scale,0,.68f*scale,.05f,.46f*scale,"FFF0B4");
            Trim(desk,.56f*scale,floor+.85f*scale,0,.16f*scale,.35f*scale,.16f*scale,"FFC54A");
            if(w>5)for(int i=0;i<9;i++)
                Trim(back,w*.33f,floor+(i+.5f)*h/9,-d*.76f+i*d*.077f,1.24f,h/9,.54f,"904823");
        }else{
            foreach(int sign in new[]{-1,1})
                Trim(back,.29f*sign,y,-.38f,.085f,h,.09f,"633826");
            for(float f=.22f;f<h;f+=.39f)Trim(back,0,floor+f,-.38f,.7f,.07f,.1f,"E9A14D");
            var chest=Box(new Vector3(x+.19f*w,floor+.28f,z-.15f),new Vector3(.68f,.56f,.65f),"B36530",slab);
            Trim(chest,0,floor+.43f,0,.71f,.09f,.67f,"E3A042");
        }
        return back;
    }

    void BeaconShell(float x,float z){
        Block support=null;
        for(int i=0;i<5;i++){
            float radius=2.4f-.235f*i,r=radius-.14f;
            Block key=null;
            for(int j=0;j<8;j++){
                float angle=j*45;
                var rotation=Quaternion.Euler(0,angle,0);
                var pos=new Vector3(x,1.01f+2.02f*i,z)+rotation*Vector3.back*r;
                var panel=Box(pos,new Vector3(radius*.82843f,2.02f,.28f),i%2==0?"FFF1C5":"D6452A",support);
                panel.name="Beacon";
                Taper(panel,1,1,0,(radius-.28f)/radius);
                if(j==0)key=panel;
                if(j%2==0){
                    Trim(panel,0,pos.y,-.15f,.39f,.98f,.07f,"21364B");
                    Trim(panel,0,pos.y-.5f,-.2f,.55f,.12f,.18f,"F1AE4A");
                }
                // Steps wind up the inside of the stone shell around a central spindle.
                float depth=radius-.32f;
                Trim(panel,0,i*2.02f+(j+.5f)*.2525f,depth*.5f+.11f,.65f,.125f,depth,"A56235");
                Trim(panel,0,i*2.02f+(j+.5f)*.2525f+.01f,depth+.05f,.23f,.285f,.23f,"593B2A");
                panel.transform.rotation=rotation;
            }
            support=key;
        }
        var gallery=Box(new Vector3(x,10.44f,z),new Vector3(4.36f,.68f,4.36f),"224051",support);
        foreach(int s in new[]{-1,1})foreach(int j in new[]{-1,1})
            Box(new Vector3(x+s*1.33f,11.88f,z+j*1.33f),new Vector3(.21f,2.2f,.21f),"3B4145",gallery);
        var light=Box(new Vector3(x,11.88f,z),new Vector3(1.45f,1.52f,1.45f),"FFF6A1",gallery);
        Trim(light,0,10.95f,0,1.8f,.34f,1.8f,"E79732");
        Roof(x,12.98f,z,3.65f,2.18f,"C43A21",gallery);
    }
}
}
