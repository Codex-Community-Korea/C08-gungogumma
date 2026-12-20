using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    void BuildRoyal(){
        BuildCanal(); // Shared wooden tray, river surface and riverbed.
        var land=Node(transform,"Royal embankments",default);
        void Island(float x,float z,float w,float d,float y){
            Solid(Bar(land,V(x,y*.5f-1,z),V(w,y+2,d),"sBDA485",default,.32f));
            for(int side=-1;side<=1;side+=2){
                Bar(land,V(x+side*(w/2-.24f),y,z),V(.47f,.25f,d),Stone);
                Bar(land,V(x,y,z+side*(d/2-.24f)),V(w,.25f,.47f),Stone);
            }
        }
        Island(-47,0,82,98,1.2f);
        Island(47,16,82,66,1.2f);
        Island(47,-39,82,20,1.2f);
        Island(52,20,60,44,6.2f);
        for(int i=0;i<10;i++)Solid(Bar(land,V(12.5f+i,1.45f+i*.5f,9),V(1,.5f,10),Stone));
        for(int k=0;k<9;k++)Solid(Bar(land,V(50,1.45f+k*.5f,-10.5f+k),V(10,.5f,1),Stone));
        for(int i=0;i<3;i++)Viaduct(0,new[]{10,34,-39}[i],i);
        for(int i=0;i<4;i++){
            var pier=Board(V(50,.46f,-27.5f+3*i),V(6,2.65f,.91f),Granite,"Market pier");
            var bridge=Board(V(50,2,-27.5f+3*i),V(7,.43f,3),Elm,"Market span",pier);
            foreach(int side in new[]{-1,1}){
                Bar(bridge.transform,V(side*3.3f,.8f,0),V(.25f,.19f,3),Brass);
                Bar(bridge.transform,V(side*3.3f,.46f,0),V(.21f,.84f,.21f),Iron);
            }
        }
        void Turret(float x,float y,float z,float r,float height,bool observatory=false){
            var body=Member(Turned(r,r*.94f,height,Stone,16),V(x,y+height/2,z),"Royal tower");
            if(observatory)clockBody=body;
            var t=body.transform;
            int floors=Mathf.FloorToInt(height/4);
            for(int j=0;j<floors;j++){
                float h=height*((j+.5f)/floors-.5f);
                Rod(t,V(0,h-height/floors*.5f+.18f,0),r*1.025f,.36f,j==0?Granite:Brass);
                for(int k=0;k<8;k++){
                    float a=45*k;
                    var p=Rad(a,r*(1-.055f*j/floors))+Vector3.up*h;
                    Bar(t,p,V(.97f,2,.21f),DarkOak,Q(0,a,0));
                    Bar(t,p+Rad(a,.13f),V(.57f,1.58f,.13f),Lit,Q(0,a,0));
                }
            }
            Rod(t,V(0,height/2-.42f,0),r*1.15f,.74f,Brass);
            Batch(t);
            float high=r*2.3f;
            var tip=Member(Turned(r*1.23f,.14f,high,observatory?Patina:"t253C69",16),V(x,y+height+high/2,z),"Spire",default,body);
            for(int i=0;i<5;i++)Rod(tip.transform,V(0,high*(i*.19f-.49f),0),r*1.25f*(1-i*.18f),.19f,i==0?Brass:Slate);
            Rod(tip.transform,V(0,high/2+.81f,0),.11f,2.5f,Brass);
            Bar(tip.transform,V(1.16f,high/2+1.55f,0),V(2.34f,1.34f,.14f),Carmine);
            if(observatory)for(int i=-1;i<=1;i++)Eye(tip.transform,default,r*1.5f,r*1.5f,.17f,Brass,Q(60,i*50,0));
            Batch(tip.transform);
        }
        Row(37,36,6,2,true,6.2f);
        Turret(-19,1.2f,10,4.7f,26,true);
        Turret(52,6.2f,26,6,23);
        foreach(int side in new[]{-1,1}){
            foreach(int end in new[]{-1,1})Turret(52+side*25,6.2f,20+end*17,3.5f,13);
            Turret(52+side*10,6.2f,14,3.1f,16);

            for(int j=0;j<4;j++){
                float x=52+side*(7+j*4.25f);
                var wall=Board(V(x,9.3f,3),V(4.24f,6.2f,2),Stone,"Curtain wall");
                for(int k=-1;k<=1;k++)Bar(wall.transform,V(k*1.47f,3.54f,0),V(.87f,.89f,2),Stone);
                Bar(wall.transform,V(0,.75f,-1.1f),V(1.65f,3.7f,.16f),Carmine);
                Bar(wall.transform,V(0,.88f,-1.21f),V(.43f,2.41f,.11f),Brass);
            }
            for(int j=0;j<5;j++)Sapling(13+side*3.5f,17+j*6,j,1.4f);
        }
        for(int j=0;j<4;j++){
            Row(-81,-39+j*12,5,j%3,true);
            Row(-48,-39+j*12,4,(j+1)%3,true);
            Row(-81,6+j*12,5,j);
            Row(-48,6+j*12,3,j,true);
        }
        Row(-23,42,3,1,true);
        Row(12,-43,6,0,true);Row(58,-43,5,2,true);
        Row(60,-10,5,1,true);Row(22,-10,4,0,true);
        for(int i=0;i<12;i++){
            Sapling(-54,-41+i*7,i,1.28f);
            Sapling(-84+i*6,-.2f,i,1.1f);
            Lamp(-12,-35+i*6);
            Lamp(12+i*6,-32);
        }
        Batch(land);
    }
}
}
