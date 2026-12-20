using UnityEngine;

namespace RuneSmash {
public partial class Diorama {
    void Keep(float x,float z){
        var foundation=Box(new Vector3(x,.16f,z),new Vector3(8.1f,.32f,6.6f),"B68657");
        var lower=Room(x,.32f,z,7.9f,6.4f,3.22f,foundation,"Keep");
        var upstairs=Box(new Vector3(x,3.68f,z),new Vector3(8.04f,.28f,6.56f),"905230",lower);
        var upper=Room(x,3.82f,z,7.9f,6.4f,3.38f,upstairs,"Keep");
        var attic=Box(new Vector3(x,7.34f,z),new Vector3(8.04f,.28f,6.56f),"905230",upper);
        var top=Room(x,7.48f,z,7.9f,6.4f,3.38f,attic,"Keep");
        var roof=Roof(x,10.86f,z,8.43f,3.72f,"B54423",top,true);
        for(int i=1;i<7;i++)
            Trim(roof,0,10.86f+i*.531f,0,8.52f-i*.105f,.14f,8.57f-i*1.106f,"CA5630");
        Trim(roof,-2.76f,14.42f,0,.96f,3,1.18f,"D39856");
        Trim(roof,-2.76f,15.88f,0,1.21f,.32f,1.4f,"F5CB84");
        foreach(int side in new[]{-1,1}){
            Trim(upstairs,side*3.24f,2.89f,-3.41f,.88f,1.81f,.09f,"A42D20");
            Trim(upstairs,side*3.24f,3.75f,-3.44f,1.09f,.12f,.14f,"FFC54A");
            Trim(upstairs,side*3.24f,2.95f,-3.49f,.43f,.43f,.05f,"FFBF47").Rotate(0,0,45);
        }
    }
    void Awning(Block b,float y,float z,float width,float depth){
        for(int i=-3;i<=3;i++){
            string c=i%2==0?"FFF0B5":"CA4328";
            Trim(b,i*width/7,y,z-depth*.5f,width/7+.008f,.11f,depth,c).Rotate(-16,0,0);
            Trim(b,i*width/7,y-depth*.14f-.11f,z-depth*.97f,width/7,.29f,.08f,c);
        }
    }
    void Market(float x,float z){
        var stall=Box(new Vector3(x,.67f,z),new Vector3(3.32f,1.34f,1.42f),"A3582D");
        foreach(int side in new[]{-1,1}){
            Trim(stall,side*1.49f,1.91f,.49f,.16f,3.26f,.19f,"6F401D");
            Trim(stall,0,.7f+side*.49f,-.72f,3.38f,.15f,.12f,"DF9237");
        }
        Awning(stall,3.56f,1,3.74f,2.34f);
        for(int i=-3;i<=3;i++)
            Trim(stall,i*.43f,1.57f,-.12f,.39f,.44f,.66f,i<0?"DF3B1B":"9ABE32");
    }
    void Forge(float x,float z){
        var house=Box(new Vector3(x,1.61f,z),new Vector3(4.63f,3.22f,3.76f),"B48158");
        Trim(house,0,1.33f,-1.92f,3.22f,2.42f,.15f,"3A2322");
        Trim(house,-.67f,.84f,-2.05f,1.11f,1.24f,.22f,"F94737");
        Trim(house,-.67f,.65f,-2.25f,.77f,.69f,.2f,"FFC54A");
        Trim(house,.69f,.57f,-2.27f,.56f,1.14f,.54f,"2E394B");
        Trim(house,.69f,1.22f,-2.27f,1.22f,.28f,.63f,"42566B");
        Roof(x,3.22f,z,5.03f,1.83f,"35425B",house,true);
        var stack=Box(new Vector3(x-1.76f,5.18f,z+.97f),new Vector3(1.05f,3.92f,1.05f),"855543",house);
        Trim(stack,0,7.04f,0,1.34f,.28f,1.34f,"CA8660");
        Trim(stack,0,7.19f,0,.78f,.06f,.78f,"493129");
    }
}
}
