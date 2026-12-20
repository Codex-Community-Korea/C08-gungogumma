using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    void TowerSquare(){
        towerGround=Decor("Meadow",Cube,Vector3.down*.22f,new Vector3(Field,.44f,Field),"8DB44F",true).GetComponent<Collider>();
        Prop("Court border",0,.015f,0,22,.026f,22,"BE8248",Cylinder);
        Prop("Flagstones",0,.048f,0,21.4f,.022f,21.4f,"EBC083",Cylinder);
        for(int ring=0;ring<3;ring++){
            int count=ring==0?21:ring==1?37:49;
            for(int j=0;j<count;j++){
                float a=(j+ring*.5f)*360/count;
                float x=Mathf.Sin(a*Mathf.Deg2Rad),z=Mathf.Cos(a*Mathf.Deg2Rad);
                float r=ring==0?4.16f:ring==1?8.15f:10.23f;
                Prop("Paver",x*r,.081f,z*r,2*Mathf.PI*r/count-.085f,.035f,ring==1?.48f:.74f,
                     j%3==0?"F5D197":j%3==1?"D7A165":"E6AF72").Rotate(0,a,0);
            }
        }
        for(int arm=0;arm<8;arm++){
            float a=arm*45;
            var v=Quaternion.Euler(0,a,0);
            for(int j=0;j<(arm%2==0?10:7);j++){
                Vector3 p=v*Vector3.forward*(11.71f+j*1.98f);
                Prop("Cobbled lane",p.x,.033f,p.z,3.45f,.078f,1.94f,j%3==0?"EBC582":"DBAB6C").Rotate(0,a,0);
            }
        }
        string[] colors={"AD3E25","344865","BE4827","874129","37405C"};
        foreach(int s in new[]{-1,1}){
            TownHouse(s*7.65f,16.2f,5.65f,5.1f,colors[s<0?1:0],false);
            TownHouse(s*18.45f,10.25f,5.98f,6.4f,colors[s<0?0:4],false);
            TownHouse(s*21.15f,-2.63f,5.26f,5.2f,colors[s<0?4:2],true);
            TownHouse(s*15.84f,-12.25f,5.38f,4.6f,colors[s<0?2:1],false);
            TownHouse(s*8.17f,-16,4.8f,4.31f,colors[s<0?4:0],true);
            for(int j=0;j<9;j++)
                Tree(s*(4.45f+2.84f*j),23.55f+Mathf.Sin(j*1.6f)*2,1.13f+(j%3)*.34f,j%3);
            for(int j=0;j<10;j++)
                Tree(s*(26.45f+1.4f*Mathf.Sin(3.7f*j)),-20.2f+4.44f*j,1.2f+(j%3)*.38f,j%3);
            Tree(s*13.24f,14,1.37f,0);Tree(s*16.5f,3.5f,1.53f,2);
            Tree(s*20,-9,1.36f,0);Tree(s*4.34f,-15.1f,1.2f,0);
            for(int j=0;j<6;j++){
                float x=s*(4.22f+j*3.66f);
                Prop("Flower bed",x,.27f,-23,3.31f,.61f,1.21f,"4B873B",Sphere);
                for(int k=-2;k<=2;k++)Prop("Poppy",x+k*.48f,.59f,-23,.39f,.45f,.37f,
                    k%2==0?"FFD751":"EF5936",Sphere);
            }
        }
        // Two low curved parapets frame the tutorial without screening the foot of the tower.
        foreach(int side in new[]{-1,1})for(int i=0;i<6;i++){
            float angle=side*(19+i*9);
            var q=Quaternion.Euler(0,angle,0);
            var p=q*Vector3.back*7.04f;
            var b=Box(p+Vector3.up*.39f,new Vector3(1.06f,.78f,.52f),"CF9861");
            Trim(b,0,.82f,0,1.1f,.17f,.61f,"FFE1A9");b.transform.rotation=q;
        }
    }
    void TownHouse(float x,float z,float width,float h,string roofColor,bool shop){
        var house=Box(new Vector3(x,h*.5f,z),new Vector3(width,h,width*.84f),"F5CF98");
        float f=width*.42f;
        for(int j=0;j<3;j++)Trim(house,0,.18f+(h-.36f)*j*.5f,0,width+.15f,.23f,2*f+.15f,j==0?"A27753":"794428");
        foreach(int s in new[]{-1,1}){
            for(int k=-1;k<=1;k++){
                Trim(house,s*(width*.5f-.075f),h*.5f,k*(f-.054f),.18f,h,.2f,"7D432A");
                Trim(house,k*width*.34f,h*.74f,s*(f+.045f),.94f,1.27f,.17f,"653825");
                Trim(house,k*width*.34f,h*.74f,s*(f+.16f),.69f,.99f,.12f,"FFB841");
                Trim(house,k*width*.34f,h*.74f,s*(f+.23f),.11f,1.04f,.075f,"653825");
                Trim(house,k*width*.34f,h*.74f,s*(f+.23f),.72f,.11f,.075f,"653825");
                Trim(house,k*width*.34f,h*.74f-.7f,s*(f+.15f),1.11f,.15f,.39f,"914525");
            }
            Trim(house,0,h*.228f,s*(f+.065f),1.19f,h*.45f,.16f,"693121");
            for(int i=-1;i<=1;i+=2){
                Trim(house,i*width*.32f,h*.27f,s*(f+.09f),.83f,1.08f,.18f,"4D3A32");
                Trim(house,i*width*.32f,h*.27f,s*(f+.19f),.53f,.79f,.12f,"FFC24E");
                Trim(house,s*width*.5f,h*.74f,i*f*.5f,.19f,1.16f,.85f,"763D23");
                Trim(house,s*(width*.5f+.08f),h*.74f,i*f*.5f,.12f,.93f,.59f,"FFBF51");
            }
        }
        if(shop){
            Awning(house,h*.49f,-f,width*.87f,1.75f);
            Trim(house,0,.62f,-f-1.05f,width*.76f,1.24f,.74f,"995B33");
            for(int k=-3;k<=3;k++)
                Trim(house,k*.45f,1.41f,-f-1.05f,.37f,.37f,.45f,k%2==0?"DF5924":"B9CC49");
        }
        var roof=Roof(x,h,z,width+.59f,width*.49f,roofColor,house,true);
        for(int j=1;j<6;j++)
            Trim(roof,0,h+width*.49f*j/6,0,width+.69f-width*.015f*j,.128f,(width+.59f)*(1-.92f*j/6)+.12f,roofColor);
        Trim(roof,.25f*width,h+.41f*width,.55f,.81f,2.66f,.89f,"BA754C");
        Trim(roof,.25f*width,h+.41f*width+1.27f,.55f,1.07f,.25f,1.16f,"F3CD8B");
        for(int j=-2;j<=2;j++){
            float u=x+j*.69f;
            Prop("Hedge",u,.42f,z+f+.83f,1.2f,.94f,1.16f,"558735",Sphere);
            Prop("Rose",u,.86f,z+f+.79f,.39f,.42f,.42f,j%2==0?"FFD756":"F47442",Sphere);
        }
    }
}
}
