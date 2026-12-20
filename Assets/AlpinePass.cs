using UnityEngine;
using static UnityEngine.PrimitiveType;

namespace RuneSmash {
public partial class Diorama {
    void AlpinePass(){
        Decor("Ice",Cube,Vector3.down*.33f,new Vector3(Balance.Board,.22f,Balance.Board),"357DA1",true);
        for(int i=0;i<78;i++){
            float x=-2.45f+(i*17%25)*.2f;
            Prop("Current",x,-.2f,-30+i*13%61,.14f,.04f,.89f+i%4*.39f,i%2==0?"62C3D6":"8ED9E3");
        }
        foreach(int s in new[]{-1,1}){
            Decor("Snow bank",Cube,new Vector3(17.05f*s,-.21f,0),new Vector3(27.9f,.42f,Balance.Board),"D8EAF2",true);
            for(int i=0;i<25;i++){
                float edge=2.96f+.48f*Mathf.Sin(i*2.4f);
                Prop("Ice shelf",s*edge,-.12f,-29.5f+i*2.42f,1.63f,.22f,2.55f,i%3==0?"AACDDD":"E1F6FF").Rotate(0,i*13%25,0);
            }
            for(int i=0;i<20;i++){
                float x=s*(9.25f+Mathf.Sin(i*.55f)*1.28f);
                Prop("Cobble track",x,.012f,-29+i*3,4.2f,.032f,3.3f,i%2==0?"B9B1AD":"CBC8C4").Rotate(0,s*12*Mathf.Cos(i*.55f),0);
            }
            for(int i=0;i<6;i++){
                Fir(s*(16.2f+i%2*3.8f),-18+i*5.4f,1.1f+i%3*.34f);
                Fir(s*(13+i%2*1.9f),-19+i*6.1f,.74f+i%3*.17f);
            }
            for(int i=0;i<3;i++)Fir(s*(5+i*2.5f),-19+i%2*1.7f,.77f+i*.17f);
            for(int i=0;i<7;i++){
                Fir(s*(22+i%3*2.65f),-27+i*5.55f,1.04f+(i%3)*.3f);
                Fir(s*(5.8f+i*2.4f),-27+i%2*3,1+i%3*.14f);
            }
            Peak(s*25.8f,23.9f,9.92f,s<0?11:9);
            Peak(s*26,11,7.85f,6.9f);
            Peak(s*14,26.5f,7.41f,s<0?6.6f:9);
            Cottage(s*18,-23,2.9f,"5E3455");
            Peak(16.3f*s,15.8f,9.7f,s>0?12:9);
            Peak(8*s,18.4f,7.2f,s>0?6:10);
            Peak(19.4f*s,7.4f,5.12f,5.85f);
        }
        // Offset defences leave one shooting lane along the right bank.
        Rampart(-9.05f,-8,11.6f,5);
        Rampart(-14.6f,-3.05f,9.4f,3,true);
        Rampart(9.33f,6,12.5f,5);
        Rampart(12.5f,-2.15f,12,4,true);
        Rampart(8,-12,9.48f,3);
        Tower(-9.7f,7,4.48f,"673D69");
        Cottage(-5.4f,10,2.76f,"BE4932");
        Cottage(7.7f,-6.35f,2.3f,"463967");
        Cottage(16.8f,-9.8f,2.8f,"923958");
        for(int j=0;j<4;j++){
            float x=(j%2==0?-1:1)*5;
            float z=(j<2?-14:12);
            var brazier=Box(new Vector3(x,.91f,z),new Vector3(1,1.82f,1),"694350");
            Trim(brazier,0,1.86f,0,1.34f,.36f,1.34f,"DA8D41");
            Trim(brazier,0,2.34f,0,.75f,.75f,.75f,"FFC54A").Rotate(22,13,35);
        }
    }
    void Fir(float x,float z,float s){
        Prop("Fir trunk",x,.57f*s,z,.42f,1.1f*s,.42f,"613E3D");
        for(int i=0;i<3;i++){
            float w=(1.93f-.44f*i)*s;
            Prop("Spruce",x,(1.43f+i*.87f)*s,z,w,1.14f*s,w,i==0?"174954":"28606B").Rotate(0,17*i,0);
            Prop("Snow",x,(1.91f+i*.87f)*s,z,w+.07f,.32f*s,w+.07f,"F3FBFF").Rotate(0,17*i,0);
        }
    }
    void Peak(float x,float z,float width,float h){
        var rock=Box(new Vector3(x,h*.295f,z),new Vector3(width,h*.59f,width),"716983");
        Taper(rock,.48f,.48f);
        var snow=Box(new Vector3(x,h*.795f,z),new Vector3(width*.49f,h*.41f,width*.49f),"E8F7FF",rock);
        Taper(snow,.08f,.08f);
    }
}
}
