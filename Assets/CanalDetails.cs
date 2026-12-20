using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    // Each fitting lives on its own load-bearing part. Combine only trim that moves together.
    void Dormer(Transform roof,int s,int style,string tile){
        var levelled=Q(-29*s,0,0);
        var at=V((style-1)*1.21f,.64f,.32f*s);
        void Detail(Vector3 p,Vector3 size,string dye,float roll=0){
            Bar(roof,at+levelled*p,size,dye,levelled*Q(0,0,roll),.012f);
        }
        Detail(default,V(1.26f,1.31f,1.36f),DarkOak);
        Detail(V(0,.08f,s*.71f),V(.88f,.79f,.13f),style==1?Lit:"iAEA389");
        Detail(V(0,.05f,s*.79f),V(.076f,.93f,.07f),Stone);
        Detail(V(0,-.39f,s*.79f),V(1.33f,.12f,.33f),Stone);
        foreach(int k in new[]{-1,1}){
            Detail(V(.39f*k,.76f,0),V(1.02f,.18f,1.86f),tile,-31*k);
            Detail(V(.39f*k,.77f,s*.94f),V(1.03f,.13f,.12f),Stone,-31*k);
        }
    }
    void CrownDome(Transform owner,float radius,float h,string metal){
        // Latitude rings form a hollow-backed cap, so the bell remains visible below the cornice.
        var m=Shape($"cap{radius}/{h}",metal,f=>{
            Vector3 P(int u,int v)=>Rad(u*15,radius*Cos(v*PI/16))+Vector3.up*(h*Sin(v*PI/16));
            for(int j=0;j<24;j++)for(int k=0;k<8;k++)
                f.Face(P(j,k),P(j+1,k),P(j+1,k+1),P(j,k+1),P(j,k));
        },true);
        Make(owner,m,default);
        for(int i=0;i<12;i++){
            var rib=Tube($"cap seam{radius}/{h}",Brass,t=>V(0,h*Sin(t*PI/2),radius*Cos(t*PI/2)),.045f,10,5);
            Make(owner,rib,default,Q(0,i*30,0));
        }
        Rod(owner,Vector3.up*h,.49f,.26f,Brass,default,12);
        Rod(owner,Vector3.up*(h+.41f),.108f,.86f,Brass,default,10);
        Make(owner,Globe(.22f,Brass,10),Vector3.up*(h+.89f));
    }
    void Prows(Transform t,float half,float width,float height){
        foreach(int s in new[]{-1,1}){
            var shape=Shape($"stem{width}/{height}","i34343D",f=>{
                Vector3 P(int a,int side,bool top){
                    float u=a/6f;
                    return V(width*u*(top?1.41f:.94f),top?height*(1+.22f*u):-height,width*side*(1-u*u)*(top?1:.84f));
                }
                for(int i=0;i<6;i++){
                    foreach(int side in new[]{-1,1})
                        f.Face(P(i,side,true),P(i,side,false),P(i+1,side,false),P(i+1,side,true),V(.6f,0,side));
                    foreach(bool top in new[]{false,true})
                        f.Face(P(i,-1,top),P(i,1,top),P(i+1,1,top),P(i+1,-1,top),top?Vector3.up:Vector3.down);
                }
                f.Face(P(0,-1,true),P(0,-1,false),P(0,1,false),P(0,1,true),Vector3.left);
            });
            Make(t,shape,Vector3.right*s*half,Q(0,s<0?180:0,0));
            for(int k=-1;k<=1;k+=2){
                var lip=Tube($"gunwale{width}/{height}/{k}",Brass,u=>V(width*u*1.41f,height*(1+.22f*u),width*k*(1-u*u)),.092f,9,6);
                Make(t,lip,Vector3.right*s*half,Q(0,s<0?180:0,0));
            }
            Bar(t,V(0,height,s*width),V(half*2,.14f,.15f),Brass);
        }
    }
    void QuayLife(){
        for(int i=0;i<10;i++){
            float x=35+5.68f*i;
            Lamp(x,12.19f,1.5f);
            if(i<7)Sapling(x+7,46.32f,i);
        }
        for(int j=0;j<4;j++)for(int i=0;i<6;i++){
            float x=-82+8.72f*i,z=5.95f+j*12.92f;
            if(i%2==0)Sapling(x,z,j*6+i,.86f);else Lamp(x,z);
        }
        for(int i=0;i<7;i++){
            Sapling(-88+3.51f*i,-46.88f,i);
            Sapling(5+5*i,-38,i,.88f);
            Sapling(86,17+4.51f*i,i);
        }
        for(int j=0;j<2;j++){
            float x=45+10*j,z=-30-4*j;
            var shed=Board(V(x,3.18f,z),V(9.64f,3.96f,4.7f),j==1?Brick:"w78603C","Rail shed");
            for(int i=-1;i<=1;i++){
                Bar(shed.transform,V(2.87f*i,-.34f,-2.39f),V(2.35f,3.36f,.19f),DarkOak);
                for(int k=-1;k<=1;k+=2)
                    Bar(shed.transform,V(2.87f*i+.58f*k,-.35f,-2.53f),V(.13f,3.46f,.09f),Elm,Q(0,0,k*19));
            }
            Batch(shed.transform);
            for(int s=-1;s<=1;s+=2)
                Board(V(x,5.73f,z+s*1.28f),V(10.34f,.33f,2.97f),Slate,"Depot pitch",shed,Q(s*24,0,0));
        }
    }
}
}
