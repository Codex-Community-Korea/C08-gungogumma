using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    Transform Prop(string id,float x,float y,float z,float w,float h,float d,string color, PrimitiveType shape=PrimitiveType.Cube){
        return Decor(id,shape,new Vector3(x,y,z),new Vector3(w,h,d),color);
    }
    void Tree(float x,float z,float scale,int kind){
        Prop("Trunk",x,.62f*scale,z,.36f,1.22f*scale,.36f,"77432A");
        string[] colors={"24785A","449649","E79025","9EC344"};
        Prop("Shade",x,.025f,z,1.88f*scale,.018f,1.88f*scale,"558245",Cylinder);
        if(kind%2==1){
            for(int i=0;i<3;i++){
                float w=(1.84f-.39f*i)*scale;
                var leaves=Prop("Fir",x,scale*(1.35f+.77f*i),z,w,1.06f*scale,w,i==0?"22695C":i==1?"268568":"60B557");
                leaves.Rotate(0,i*21,0);
            }
        }else{
            Prop("Orchard",x,1.94f*scale,z,1.88f*scale,2.26f*scale,1.88f*scale,colors[kind%4],Sphere);
            Prop("Crown",x+.54f*scale,2.2f*scale,z+.22f,1.27f*scale,1.46f*scale,1.2f*scale,kind==2?"F4B234":"60AC46",Sphere);
        }
    }
    Transform tabletop;
    void TableView(bool show){
        if(!tabletop || tabletop.gameObject.activeSelf==show)return;
        tabletop.gameObject.SetActive(show);
        cam.backgroundColor=show?new Color(.29f,.2f,.19f):
            level==2?new Color(.46f,.62f,.75f):new Color(.13f,.4f,.48f);
    }
    void Surroundings(){
        float n=Balance.Board;
        tabletop=new GameObject("Desk and props").transform;
        tabletop.SetParent(transform);
        void OnDesk(Transform t)=>t.SetParent(tabletop,true);
        var floor=new GameObject("Catch fallen pieces").AddComponent<BoxCollider>();
        floor.transform.SetParent(transform);floor.center=Vector3.down*2.65f;floor.size=new Vector3(340,1,340);
        OnDesk(Prop("Desk",0,-2.65f,0,340,1,340,"824533"));
        for(int i=-14;i<=14;i++)OnDesk(Prop("Slat",0,-2.13f,i*8,260,.03f,.053f,"512623"));
        Decor("Walnut",Cube,Vector3.down*1.26f,new Vector3(n+.67f,1.68f,n+.67f),"52291F",true);
        Prop("Brass edge",0,-.55f,0,n+.8f,.21f,n+.8f,"F6A246");
        Prop("Foot",0,-1.86f,0,n+.95f,.32f,n+.95f,"46221D");
        var sketch=Prop("Sketch",-41,-2.07f,-3,13,.1f,20,"FFECBC");sketch.Rotate(0,-22,0);OnDesk(sketch);
        var pencil=Prop("Pencil",-36,-1.69f,0,.68f,.66f,15,"F9AD35");pencil.Rotate(0,-22,0);OnDesk(pencil);
        OnDesk(Prop("Coffee cup",39,1,8,8,3.15f,8,"286576",Cylinder));
        OnDesk(Prop("Porcelain rim",39,4.15f,8,8.08f,.09f,8.08f,"FFF0C1",Cylinder));
        OnDesk(Prop("Coffee",39,4.26f,8,7.42f,.03f,7.42f,"3D241B",Cylinder));
        TableView(!playing || distance>=74);
        if(level!=0)return;
        Decor("Turf",Cube,Vector3.down*.22f,new Vector3(n,.44f,n),"80AD5B",true);
        Prop("Road",0,.01f,0,4.5f,.02f,n,"BD8C59");
        Prop("Lane",0,.01f,1,n,.025f,3.7f,"CB9D64");
        Prop("Courtyard",0,.035f,0,15,.018f,15,"A46849",Cylinder);
        Prop("Paving",0,.055f,0,14.35f,.017f,14.35f,"EDBE7E",Cylinder);
        for(int i=0;i<28;i++){
            float a=i*Mathf.PI/14;
            Prop("Inlaid stone",Mathf.Sin(a)*6.35f,.084f,Mathf.Cos(a)*6.35f,1.31f,.034f,.8f,i%2==0?"F6D197":"D9A765").Rotate(0,i*360f/28,0);
        }
        for(int i=-15;i<=15;i++){
            if(Mathf.Abs(i)<4)continue;
            for(int k=-1;k<=1;k++)
                Prop("Sett",k*1.46f,.048f,i*2,1.38f,.046f,1.89f,(i+k)%2==0?"E5B978":"F5CE8D");
        }
        Prop("Canal",0,.078f,-15,n,.1f,4.5f,"249CBA");
        for(int s=-1;s<=1;s+=2){
            Prop("Bank",0,.15f,-15+s*2.34f,n,.28f,.36f,"BC8954");
            Prop("Rail",s*2.26f,.99f,-15,.17f,.2f,6.5f,"63342A");
            for(int j=-1;j<=1;j++){
                Prop("Post",s*2.26f,.69f,-15+j*3,.39f,1.32f,.39f,"864326");
                Prop("Cap",s*2.26f,1.38f,-15+j*3,.47f,.14f,.47f,"FFB43B");
            }
            for(int i=0;i<13;i++)
                Prop("Ripple",s*(3.4f+i*2.13f),.14f,-16.39f+(i*7%5)*.65f,1.24f,.035f,.13f,i%2==0?"72D7E0":"A2EADF");
        }
        for(int j=-4;j<=4;j++)
            Decor("Bridge plank",Cube,new Vector3(0,.48f-.018f*j*j,-15+j*.74f),new Vector3(4.6f,.26f,.72f),j%2==0?"B05C2F":"D2853D",true);
        for(int s=-1;s<=1;s+=2){
            Cottage(s*25,-5,3.3f,s<0?"376487":"B44C39");
            Cottage(s*12,25,3.8f,s<0?"C84626":"DB942E");
            for(int i=0;i<8;i++){
                Tree(s*(27.6f+i%2),-10+i*5.3f,.94f+i%3*.23f,i%4);
                Tree(s*(4+i*3.3f),28-i%2,.92f+i%3*.21f,i%3);
            }
            for(int i=0;i<2;i++){
                float x=s*(10+i*13);
                Prop("Wheat field",x,.035f,-25.3f,10.45f,.07f,6.75f,"AB6238");
                for(int row=0;row<7;row++)
                    Prop("Furrow",x,.19f,-28+row*.9f,10,.32f,.64f,i==0?"F2B03D":"A5C24B");
                for(int j=-2;j<=2;j++)
                    Prop("Fence post",x+j*2.55f,.54f,-21.73f,.22f,1.08f,.22f,"834837");
                Prop("Fence rail",x,.77f,-21.73f,10.5f,.21f,.15f,"D49550");
            }
            Cottage(s*17,-8,2.61f,s<0?"B54529":"D79521");
            Cottage(s*17,5,3.22f,s<0?"227B79":"BF3D23");
            Cottage(s*6,15.5f,2.95f,s>0?"356695":"CF4A24");
            for(int i=0;i<5;i++)Tree(s*(18.96f+(i%2)*1.45f),-4+i*5,1+(i%3)*.21f,i%4);
            for(int i=0;i<5;i++)Tree(s*(4+i*3.55f),19+(i%2),.8f+(i%3)*.31f,(i+1)%4);
            for(int i=0;i<4;i++)Tree(s*(6+i*4.22f),-19.4f+(i%2),.7f+i*.09f,i%3);
            Tree(s*15,-3,.94f,0);Tree(s*13.5f,-11,1.1f,2);
            for(int i=0;i<6;i++){
                float xx=s*(5.2f+i*2.2f);
                Prop("Flower bed",xx,.3f,-11.4f,1.87f,.68f,.85f,"4B873B",Sphere);
                Prop("Blossoms",xx+.24f,.62f,-11.31f,.47f,.51f,.52f,i%2==0?"F97345":"FFE095",Sphere);
            }
        }
    }
}
}
