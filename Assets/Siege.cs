using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    internal Block barricade,screenWall;
    internal bool Breached=>!barricade || barricade.falling;

    System.Collections.IEnumerator ShedGate(Block debris,Collider collider){
        yield return new WaitForSeconds(.9f);
        if(!debris)yield break;
        collider.enabled=false;
        for(float t=0;t<1 && debris;t+=Time.deltaTime/.65f){
            debris.transform.localScale=Vector3.one*(1-t*t);
            yield return null;
        }
        if(debris)Destroy(debris.gameObject);
    }
    // The gate and its return wall stand independently of the core's gold pier.
    void RiverFort(){
        const float x=-9.3f;
        BridgeSpan();
        Box(new Vector3(-12.4f,.85f,-2.74f),new Vector3(3.16f,6.68f,7.73f),"AE7046");
        barricade=Box(new Vector3(x,9.95f,-2),new Vector3(1.6f,11.5f,6.7f),"965126");
        barricade.name="River gate";
        for(int j=-3;j<=3;j++){
            Trim(barricade,.85f,9.94f,j*.94f,.17f,11.36f,.86f,j%2==0?"B56833":"794427");
            foreach(float y in new[]{5.2f,10.45f,14.88f})
                Trim(barricade,1.09f,y,j*.94f,.18f,.21f,.21f,"FFCB3B");
        }
        foreach(float y in new[]{5.2f,10.45f,14.88f})
            Trim(barricade,.91f,y,0,.25f,.48f,6.92f,"354666");
        // The cross-wall masks the core in the opening view. The gate is its outside support.
        screenWall=Box(new Vector3(-13.65f,10.5f,-5.95f),new Vector3(10.32f,12.6f,1.17f),"E9B576",barricade);
        screenWall.name="Shield wall";
        foreach(float y in new[]{4.75f,14.1f,16.52f})
            Trim(screenWall,0,y,0,10.53f,.51f,1.48f,"AE7046");
        for(int i=-2;i<=2;i++)Trim(screenWall,i*2.12f,17.27f,0,1.25f,1.06f,1.34f,"F5CE8A");
        for(int j=-1;j<=1;j+=2){
            Trim(screenWall,j*4.39f,10.32f,-.67f,1.05f,11.27f,.52f,"F7CE90");
            Trim(screenWall,j*3.15f,12.01f,-.63f,.41f,2.03f,.18f,"452923");
            Trim(screenWall,j*3.15f,11.32f,-.67f,1.12f,.34f,.22f,"452923");
        }
        Trim(screenWall,0,14.18f,-.98f,5.12f,.3f,.32f,"F4AB34");
        Trim(screenWall,0,10.84f,-.93f,3.82f,6.64f,.15f,"B6312C");
        for(int i=-4;i<=4;i++){
            float h=2.21f-Mathf.Abs(i)*.39f;
            Trim(screenWall,i*.42f,7.56f-h*.5f,-.93f,.43f,h,.18f,"B6312C");
        }
        foreach(int s in new[]{-1,1})Trim(screenWall,s*1.73f,10.87f,-1.06f,.13f,6.61f,.14f,"FFCB3B");
        Trim(screenWall,0,11.1f,-1.07f,.47f,3.63f,.12f,"FFCB3B");
        Trim(screenWall,0,11.55f,-1.12f,2.46f,.47f,.09f,"FFF6A1");
        Trim(screenWall,0,9.14f,-1.11f,1.17f,.4f,.1f,"FFCB3B");
        // A watchtower on the far bank and a stepped curtain wall along the river.
        for(int i=0;i<5;i++){
            float z=2.95f+3.15f*i,px=-10.4f-i*.73f;
            float h=i==0?16.2f:Mathf.Lerp(13,8,i*.24f);
            var baseStone=Box(new Vector3(px,.8f,z),new Vector3(3.77f,6.8f,3.21f),"AE7046");
            var parapet=Box(new Vector3(px,(4.2f+h)*.5f,z),new Vector3(3.53f,h-4.2f,3.18f),"F2C387",baseStone);
            Trim(parapet,0,h-.23f,0,3.9f,.56f,3.26f,"D49D63");
            for(int k=-1;k<=1;k++)Trim(parapet,k*1.41f,h+.53f,-1.18f,.88f,1.03f,.82f,"F5CE8A");
            Trim(parapet,1.81f,h-2.51f,0,.16f,2.16f,.42f,"452923");
            if(i==0){
                var top=Roof(px,h+.99f,z,4.44f,3.76f,"B74627",parapet);
                Pennant(top,h+4.75f,"FFC54A");
            }
        }
    }

    void BridgeSpan(){
        // Two open arches carry the roadway, with real openings down to the river.
        for(int i=-1;i<=1;i++){
            float x=1.2f+i*12;
            Box(new Vector3(x,.24f,-2),new Vector3(2.21f,5.83f,6.8f),"AE7046");
            for(int j=-1;j<=1;j+=2){
                Prop("Cutwater",x,-.58f,-2+j*3.37f,2.73f,3.97f,2.51f,"D49D63");
                Prop("Pier cap",x,1.48f,-2+j*3.37f,2.91f,.31f,2.77f,"EAC18B");
            }
        }
        foreach(float mid in new[]{-4.8f,7.2f}){
            for(int k=-8;k<=8;k++){
                float u=k/8.5f;
                float under=-1.09f+3.95f*Mathf.Sqrt(1-u*u);
                var block=Box(new Vector3(mid+u*5.01f,(4.17f+under)*.5f,-2),new Vector3(.6f,4.17f-under,6.1f),k%3==0?"E9B576":"EAC18B");
                foreach(int s in new[]{-1,1})Trim(block,0,under+.35f,3.13f*s,.63f,.75f,.27f,"F7D398");
            }
        }
        for(int i=0;i<13;i++){
            float x=-10.8f+2*i;
            foreach(int s in new[]{-1,1}){
                var edge=Box(new Vector3(x,4.37f,-2+s*2.88f),new Vector3(2,.53f,.54f),"F7CE90");
                Trim(edge,0,4.93f,0,.67f,.71f,.64f,"E9B576");
                if(i%3==0){
                    Trim(edge,0,5.58f,0,.24f,1.74f,.24f,"77432A");
                    Trim(edge,0,6.32f,0,.56f,.78f,.55f,"FFF6A1");
                    Trim(edge,0,6.77f,0,.74f,.2f,.68f,"354666");
                }
            }
        }
    }
}
}
