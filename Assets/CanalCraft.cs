using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    void Boulevards(){
        var civic=Node(transform,"Town paving",default);
        void Avenue(float x,float z,float endX,float endZ,float w,float h=1.223f){
            Vector3 a=V(x,h,z),b=V(endX,h,endZ);
            var q=Quaternion.FromToRotation(Vector3.right,b-a);
            var mid=(a+b)*.5f;float len=(a-b).magnitude;
            Bar(civic,mid,V(len,.034f,w),"s897265",q,0);
            foreach(int s in new[]{-1,1}){
                Bar(civic,mid+q*V(0,.035f,w*.52f*s),V(len,.095f,.41f),"sDAC29B",q,0);
                Bar(civic,mid+q*V(0,.024f,w*.27f*s),V(len,.038f,.076f),"sB8997D",q,0);
            }
        }
        for(int j=0;j<4;j++)Avenue(-90,-4.76f+j*12.92f,-36,-4.76f+j*12.92f,3.3f,1.215f);
        for(int i=0;i<3;i++)Avenue(-73+i*17.65f,-5,-73+i*17.65f,49,1.41f);
        Avenue(-57,-39,-37,-18,4.2f);Avenue(-37,-18,-27,-16,4.2f);
        Avenue(-27,-16,-4,-5,3.4f);Avenue(-4,-5,1,-5,3.39f);
        Avenue(-11,-6,-11,26,3.85f);Avenue(-40,29,-2,29,3.86f);
        Avenue(-42,11,-35,30,3.31f);Avenue(-41,-29,-10,-29,2.92f);
        Avenue(-38,8,-14,8,3.1f);
        Avenue(31,23,89,23,3.24f,1.53f);
        Avenue(21,-36,54,-36,3.18f);
        Bar(civic,V(-68.4f,1.218f,-22.2f),V(40.6f,.039f,30.9f),"p778436");
        for(int j=0;j<4;j++){
            float x=-65,z=-18;
            var p=Rad(j*90+13,10);
            Avenue(x+p.x*.36f,z+p.z*.36f,x+p.x*1.63f,z+p.z*1.63f,1.53f,1.268f);
        }
        for(int i=0;i<33;i++){
            var p=V(-65,1.265f,-18)+Rad(i*360f/33,7.01f);
            Bar(civic,p,V(1.43f,.067f,1.49f),Stone,Q(0,i*360f/33,0),0);
        }
        for(int i=0;i<14;i++){
            var p=V(-77,1.29f,-29)+Rad(i*138,2.6f+i%4*.65f);
            Rod(civic,p,.49f,.053f,Pine,default,8);
            if(i%3==0)Make(civic,Globe(.24f,"rF39E90",6),p+Vector3.up*.17f);
        }
        for(int i=0;i<12;i++){
            float x=-83+2.46f*i;
            Sapling(x,-37.5f,i);Sapling(x,-8,i);
            if(i<9)Sapling(-85.5f,-10-3*i,i);
        }
        for(int j=0;j<10;j++){
            Sapling(-10.1f,3.46f*j-26,j,.77f);
            Sapling(-37.1f,12.72f+3.54f*j,j,.78f);
            Sapling(-7+2.55f*j,19+.43f*j,j);
            Sapling(7.4f+j*2.95f,-34.51f,j);
        }
        for(int j=0;j<12;j++){
            float x=-49.2f+j*2.9f;
            float z=-34+(x+52)*.67f;
            if(j<6)Sapling(x,z,j);
            Lamp(x+1.6f,z+1);
        }
        for(int j=0;j<4;j++){
            Board(V(-79+j*7.8f,1.95f,-13),V(4.2f,1.45f,.94f),Pine,"Hedge");
            var bench=Board(V(-68.4f+j*3.71f,2,-29),V(3.2f,.32f,1.26f),Elm,"Park bench");
            Bar(bench.transform,V(0,.51f,.55f),V(3.22f,.84f,.13f),Elm);
            foreach(int k in new[]{-1,1})Bar(bench.transform,V(k*1.3f,-.42f,0),V(.16f,.83f,.87f),Iron);
        }
        for(int i=0;i<21;i++){
            float z=-34+i*4;
            float x=z< -25?-3:z< -5?-2+(z+25)*.5f:z<18?8+(z+5)*.68f:24-(z-18)*1.14f;
            if(i%2==0)Lamp(x-6.72f,z);
            if(z>24)Lamp(x+7.2f,z,1.5f);
        }
        Row(-4,23,3,1,true);Row(12,42,3,1,false,1.5f);
        Row(-2,6,2,2,true);Row(-18,-35,2,2,true);
        for(int j=0;j<3;j++){
            for(int i=0;i<5;i++){
                var p=V(52+2.16f*i,2.21f,14+j*2.3f);
                var bin=Board(p,V(1.98f,1.42f,2),j==0?Elm:DarkOak,"Crate");
                foreach(int s in new[]{-1,1})Bar(bin.transform,V(s*.61f,0,0),V(.16f,1.48f,2.12f),Iron,default,0);
            }
            var bollard=Member(Turned(.69f,.59f,1.36f,Iron),V(50+j*6,2.1f,11.53f),"Bollard");
            Rod(bollard.transform,V(0,.67f,0),.84f,.24f,Brass);
        }
        for(int i=0;i<10;i++){
            var stone=Board(V(39+i*3.5f,1.64f,-38),V(3.31f,.58f,2.81f),Granite,"Freight yard");
            for(int j=0;j<=i%3;j++)Rod(stone.transform,V(.87f*j-.84f,1.13f,0),.38f,1.71f,j%2==0?Patina:Elm);
        }

        for(int j=0;j<8;j++){
            Sapling(-86.5f+4.2f*j,-40.52f,j,.81f);
            Sapling(-57.67f+j*3.02f,-11.22f,j,.91f);
            Sapling(1.65f+j*4.04f,46.51f,j);
            if(j<6)Sapling(37+j*4.5f,20.69f,j);
        }
        Batch(civic);
    }
    void SmokeTrail(Block source,Vector3 offset,float speed){
        StartCoroutine(ChimneyPlume(source,offset,speed));
    }
    System.Collections.IEnumerator ChimneyPlume(Block source,Vector3 offset,float speed){
        var bits=new Transform[7];
        for(int i=0;i<bits.Length;i++)bits[i]=Make(transform,Globe(1,"sB1AFA6",8,.14f),source.transform.TransformPoint(offset));
        while(source&&!source.falling&&source.gameObject.activeSelf){
            for(int i=0;i<bits.Length;i++){
                float t=Repeat((Time.time-canalStart)*.43f+i/7f,1);
                var p=source.transform.TransformPoint(offset);
                bits[i].position=p+V(t*t*8,t*6,.41f*Sin(19*t))*speed;
                bits[i].localScale=Vector3.one*(.6f+Sin(t*PI)*.66f)*(1-t)*speed;
            }
            yield return null;
        }
        foreach(var t in bits)Destroy(t.gameObject);
    }
}
}
