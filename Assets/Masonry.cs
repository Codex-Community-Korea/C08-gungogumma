using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash {
public partial class Diorama {
    readonly List<List<Block>> ramparts = new List<List<Block>>();
    readonly string[] stone = { "EBCB9D","E1BD8C","F1D7AB","D6B58B","E5C79F" };

    // Offset alternate rows so a stone can bridge two neighbours below it.
    void Rampart(float x,float z,int width,int rows,bool alongZ=false){
        int id=ramparts.Count;
        var wall=new List<Block>();ramparts.Add(wall);
        for(int row=0;row<=rows;row++){
            bool merlon=row==rows;
            for(int j=0;j<width;j++){
                if(merlon && (j&1)!=0)continue;
                float offset=(j-(width-1)*.5f+(!merlon && row%2==1?.42f:0))*Balance.BrickWidth;
                var position=new Vector3(x+(alongZ?0:offset),(row+.5f)*Balance.Course,z+(alongZ?offset:0));
                string color=merlon?"FFE2B2":row==0?"AE865F":stone[(row*13+j*7+id)%stone.Length];
                var b=Box(position,new Vector3(Balance.BrickWidth-.026f,Balance.Course-.018f,Balance.BrickWidth-.026f),color);
                if(row==rows-1 && !alongZ && j%4==2){
                    float side=z<0?-1:1;
                    string cloth=z<0?"245886":"AE3924";
                    Trim(b,0,position.y-.49f,side*.526f,.77f,1.54f,.064f,cloth);
                    Trim(b,0,position.y+.24f,side*.57f,.99f,.12f,.11f,"EFB854");
                    Trim(b,0,position.y-.43f,side*.58f,.14f,.62f,.05f,"FFE9A1");
                    Trim(b,0,position.y-.46f,side*.58f,.44f,.14f,.05f,"FFE9A1");
                }
                b.gameObject.name="Stone";
                b.wall=id;b.row=row;b.along=offset;wall.Add(b);
            }
        }
    }
    // Only detach bricks without an unbroken path through overlapping rows to the base.
    void Settle(int id){
        var wall=ramparts[id];
        wall.RemoveAll(b=>!b || b.falling || !b.gameObject.activeSelf);
        foreach(var b in wall){
            if(b.row==0)continue;
            bool supported=false;
            foreach(var below in wall){
                if(below.row>=b.row)break;
                if(!below.falling && below.row==b.row-1 && Mathf.Abs(b.along-below.along)<Balance.BrickWidth*.91f){
                    supported=true;break;
                }
            }
            if(!supported)b.Fall(Vector3.zero,b.transform.position);
        }
    }
    public int holes;
    void SpearHit(RaycastHit hit,Vector3 force){
        var b=hit.collider.GetComponent<Block>();
        if(!b)return;
        if(b.wall<0 || b.falling){
            Knock(b,force,hit.point);
        }else{
            float power=Mathf.Clamp01(force.magnitude/48);
            float radius=.26f+1.42f*power;
            // Project into the wall to make front/back impacts consistent.
            Vector3 center=hit.point-hit.normal*.46f;
            foreach(var stone in ramparts[b.wall]){
                if(!stone||stone.falling)continue;
                Vector3 offset=stone.transform.position-center;
                if(stone!=b && offset.sqrMagnitude>radius*radius)continue;
                Vector3 kick=force.normalized*(2.4f+power*9)+offset*3.2f+Vector3.up*1.45f;
                stone.Fall(stone.mass*kick,stone.transform.position-hit.normal*.18f);
                stone.body.angularVelocity=Vector3.Cross(kick,Vector3.up)*.67f;
                holes++;
            }
            Settle(b.wall);
        }
        Burst(hit.point,"FFC54A",14);
        Burst(hit.point,"EFC993",11);
        Sound(impactSound,.74f);
    }
}
}
