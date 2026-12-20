using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash {
public partial class Diorama {
    class StoneCell {
        public Block block;
        public bool grounded;
        public List<Vector2> outline;
        public Vector2 center;
        public readonly Dictionary<int,Vector3> joints=new();
    }
    readonly List<List<StoneCell>> ramparts=new();
    readonly List<Vector3> wallNormals=new();
    static readonly string[][] StoneColors={
        new[]{"EBCB9D","D4AD81","F1D7AB","CEAA83","E5C79F"},
        new[]{"93B5BB","97A5AA","B8CFCA","96B4AF","C5C7B6"},
        new[]{"A7919B","BAA4A1","BD9290","967C89","D6A890"}
    };

    void Rampart(float x,float z,float length,int rows,bool alongZ=false){
        int id=ramparts.Count;
        var wall=new List<StoneCell>();ramparts.Add(wall);
        var rng=new System.Random(2317+level*193+id*31);
        float Jitter()=>(float)rng.NextDouble()-.5f;
        int columns=Mathf.Max(2,Mathf.RoundToInt(length/Balance.StoneWidth));
        float width=length/columns,height=rows*Balance.Course;
        var sites=new List<Vector2>();
        for(int row=0;row<rows;row++)for(int j=0;j<columns;j++){
            float shift=(row%2==0?-.12f:.12f)+Jitter()*.54f;
            sites.Add(new Vector2((j+.5f+shift)*width-length*.5f,(row+.5f+Jitter()*.7f)*Balance.Course));
        }
        var rot=Quaternion.Euler(0,alongZ?-90:0,0);
        wallNormals.Add(rot*Vector3.forward);
        Vector3 World(Vector2 p)=>new Vector3(x,0,z)+rot*(Vector3)p;
        var palette=StoneColors[level==3?1:level==4?2:0];
        void Stone(List<Vector2> poly,Vector2 center,bool cap){
            var g=new GameObject("Fieldstone");
            g.transform.SetParent(transform);
            g.transform.SetPositionAndRotation(World(center),rot);
            var mesh=Fieldstone.Solid(poly,center,.535f+Jitter()*.026f);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            string color=cap?palette[2]:palette[rng.Next(palette.Length)];
            g.AddComponent<MeshRenderer>().sharedMaterials=new[]{Art.Paint(color),Art.Paint(level==0?"75533E":level==3?"364C54":"503945")};
            var col=g.AddComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
            var b=g.AddComponent<Block>();b.mass=Mathf.Max(.4f,mesh.bounds.size.x*mesh.bounds.size.y*.37f);
            b.wall=id;b.cell=wall.Count;blocks.Add(b);
            wall.Add(new StoneCell{block=b,outline=poly,center=center});
        }
        for(int i=0;i<sites.Count;i++){
            var poly=Fieldstone.Cell(sites,i,length*.5f,height);
            Stone(poly,sites[i],false);
            for(int k=0;k<poly.Count;k++){
                var a=poly[k];var b=poly[(k+1)%poly.Count];
                if((a-b).sqrMagnitude<.0001f)continue;
                var mid=(a+b)*.5f;
                if(mid.y<.0001f){wall[i].grounded=true;continue;}
                float dist=(sites[i]-mid).sqrMagnitude;
                for(int j=0;j<i;j++){
                    if(Mathf.Abs((sites[j]-mid).sqrMagnitude-dist)>.0001f)continue;
                    wall[i].joints[j]=wall[j].joints[i]=World(mid);break;
                }
            }
        }
        for(int i=0;i<columns;i+=2){
            float u=(i+.5f)*width-length*.5f;
            int anchor=0;
            Vector2 foot=new(u,height);
            for(int j=1;j<sites.Count;j++)
                if((sites[j]-foot).sqrMagnitude<(sites[anchor]-foot).sqrMagnitude)anchor=j;
            float h=.72f+Jitter()*.16f;
            Stone(new List<Vector2>{foot+new Vector2(-.52f,0),foot+new Vector2(.52f,0),
                foot+new Vector2(.44f,h),foot+new Vector2(-.46f,h)},foot+Vector2.up*h*.5f,true);
            int top=wall.Count-1;
            wall[top].joints[anchor]=wall[anchor].joints[top]=World(foot);
            if(!alongZ && i%6==2){
                var b=wall[top].block;
                float side=z<0?-1:1;
                string cloth=level==0?"245886":level==3?"127175":"AE3924";
                Trim(b,0,height-.65f,side*.31f,.77f,1.54f,.064f,cloth);
                Trim(b,0,height+.1f,side*.35f,.99f,.12f,.11f,"EFB854");
                Trim(b,0,height-.63f,side*.36f,.17f,.62f,.05f,"FFE9A1");
                Trim(b,0,height-.63f,side*.36f,.44f,.16f,.05f,"FFE9A1");
            }
        }
    }
    // Both halves are ejected. The missing stone no longer anchors its neighbours.
    void Unseat(Block b){
        var wall=ramparts[b.wall];var cell=wall[b.cell];
        foreach(int other in cell.joints.Keys)wall[other].joints.Remove(b.cell);
        cell.joints.Clear();cell.block=null;
    }
    void Settle(int id){
        var wall=ramparts[id];
        var reached=new HashSet<int>();
        var queue=new Queue<int>();
        bool Standing(int i)=>wall[i].block && wall[i].block.gameObject.activeSelf && !wall[i].block.falling;
        for(int i=0;i<wall.Count;i++)if(wall[i].grounded&&Standing(i)){reached.Add(i);queue.Enqueue(i);}
        // A contact supports weight only from below. A long horizontal chain cannot hang by one end.
        while(queue.Count>0){
            int i=queue.Dequeue();
            foreach(var link in wall[i].joints){
                int k=link.Key;
                if(!Standing(k)||reached.Contains(k))continue;
                if(wall[k].center.y-wall[i].center.y<.15f || link.Value.y>wall[k].center.y+.03f)continue;
                reached.Add(k);queue.Enqueue(k);
            }
        }
        for(int i=0;i<wall.Count;i++)if(!reached.Contains(i)&&Standing(i)){
            var b=wall[i].block;
            Vector3 outward=wallNormals[id]*((i%2==0?1:-1)*1.6f);
            b.Fall((outward+Vector3.down*.8f)*b.mass,b.transform.position);
            b.body.angularVelocity=Vector3.Cross(outward,Vector3.up)*1.4f;
        }
    }
    public int holes;
    void SpearHit(RaycastHit hit,Vector3 force){
        if(level==1 && hit.collider==sling.pin){EjectPin(hit,force);return;}
        var b=hit.collider.GetComponent<Block>();
        if(!b)return;
        if(b.wall<0 || b.falling){
            float strength=Mathf.Clamp01(force.magnitude/48);
            Shatter(b,hit.point,force.normalized*(2+strength*4),2.6f+strength*3);
            StartCoroutine(Puncture(hit.point,hit.point,force.normalized,Mathf.Clamp01(force.magnitude/48)));
        }
        else{
            float power=Mathf.Clamp01(force.magnitude/48);
            BoreWall(b,hit.point,force.normalized,power);
            holes++;
            float travel=.53f/Mathf.Max(.55f,Mathf.Abs(Vector3.Dot(hit.normal,force.normalized)));
            StartCoroutine(Puncture(hit.point,hit.point+force.normalized*travel,force.normalized,power));
            Settle(b.wall);
        }
        Sound(impactSound,.66f);
    }
}
}
