using System.Collections;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    AudioSource speaker;
    AudioClip cutSound, impactSound;
    readonly System.Random pitchNoise=new System.Random(7);
    public bool muted;

    void SetupAudio(){
        if(!FindAnyObjectByType<AudioListener>())cam.gameObject.AddComponent<AudioListener>();
        speaker=gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake=false;
        cutSound=Synthesize(true);
        impactSound=Synthesize(false);
        muted=PlayerPrefs.GetInt("mute",0)!=0;
    }
    void OnDestroy(){
        if(cutSound)Destroy(cutSound);
        if(impactSound)Destroy(impactSound);
    }
    AudioClip Synthesize(bool slash){
        const int rate=24000;
        int n=(int)(rate*(slash?.33f:.25f));
        var pcm=new float[n];
        float tone=0,low=0;
        for(int i=0;i<n;i++){
            float time=(float)i/rate, x=(float)i/n;
            float noise=(float)pitchNoise.NextDouble()*2-1;
            low+=.23f*(noise-low);
            float hz=slash?1900*Mathf.Exp(-x*7)+420:160*Mathf.Exp(-x*6)+56;
            tone+=hz*2*Mathf.PI/rate;
            float sample=slash? (noise-low)*.39f+.23f*Mathf.Sin(tone)+.13f*Mathf.Sin(13300*time)
                             :low*.65f+.56f*Mathf.Sin(tone);
            pcm[i]=sample*Mathf.Clamp01(i/42f)*Mathf.Exp(-x*(slash?5:6));
        }
        var clip=AudioClip.Create(slash?"Cut":"Impact",n,1,rate,false);
        clip.SetData(pcm,0);
        return clip;
    }
    void Sound(AudioClip clip,float volume){
        if(!muted && clip) speaker.PlayOneShot(clip,volume);
    }
    IEnumerator Puncture(Vector3 entry,Vector3 exit,Vector3 axis,float power){
        var flash=Art.Part(transform,"Flash",PrimitiveType.Sphere,"FFF6A1");
        flash.position=entry-axis*.045f;
        var chips=new Transform[14];
        var jets=new Vector3[chips.Length];
        var grain=level==1?"B3D3CF":level==2?"CDAEAB":"FAD699";
        for(int i=0;i<chips.Length;i++){
            chips[i]=Art.Part(transform,"Chip",PrimitiveType.Cube,i%4==0?"FFC54A":grain);
            Vector3 spread=Vector3.ProjectOnPlane(Random.onUnitSphere,axis);
            jets[i]=spread*Random.Range(.26f,.71f)+axis*(i<5?-.28f:Random.Range(.65f,1.6f))*(.6f+power*.5f);
            chips[i].rotation=Quaternion.LookRotation(jets[i]);
        }
        for(float t=0;t<1;t+=Time.deltaTime/.24f){
            flash.localScale=Vector3.one*(.36f*Mathf.Clamp01(1-t*4));
            for(int i=0;i<chips.Length;i++){
                float f=i<5?t:Mathf.Clamp01((t-.08f)/.92f);
                chips[i].position=(i<5?entry:exit)+jets[i]*f-Vector3.up*f*f*.29f;
                chips[i].localScale=new Vector3(.087f,.073f,i%4==0?.36f:.13f)*(1-f);
            }
            yield return null;
        }
        Destroy(flash.gameObject);
        foreach(var chip in chips)Destroy(chip.gameObject);
    }
    IEnumerator SlashLight(Block upper,Mesh mesh,Vector3 direction){
        Vector3[] pts=mesh.vertices;
        float lo=float.PositiveInfinity,hi=float.NegativeInfinity;
        Vector3 from=Vector3.zero,to=Vector3.zero;
        foreach(int idx in mesh.GetTriangles(1)){
            Vector3 pt=pts[idx]+upper.transform.position;
            float x=Vector3.Dot(pt,direction);
            if(x<lo){lo=x;from=pt;}
            if(x>hi){hi=x;to=pt;}
        }
        // Project the glowing seam onto the camera side of the cut, never past its ends.
        Vector3 mid=(from+to)/2;
        Vector3 toward=(cam.transform.position-mid).normalized;
        float depth=0;
        foreach(int idx in mesh.GetTriangles(1))
            depth=Mathf.Max(depth,Vector3.Dot(upper.transform.position+pts[idx]-mid,toward));
        from+=toward*(depth+.06f);to+=toward*(depth+.06f);
        var glow=Art.Part(transform,"Slash",PrimitiveType.Cylinder,"F94737");
        var edge=Art.Part(transform,"Flash",PrimitiveType.Cylinder,"FFF6A1");
        var sparks=new Transform[6];
        for(int j=0;j<sparks.Length;j++)
            sparks[j]=Art.Part(transform,"Ember",PrimitiveType.Cube,j%2==0?"FFC54A":"FFF6A1");
        for(float elapsed=0;elapsed<.4f;elapsed+=Time.deltaTime){
            float t=elapsed/.4f, shrink=1-t;
            Vector3 end=Vector3.Lerp(from,to,Mathf.Min(1,t*8+.03f));
            Art.Join(glow,from,end,.19f*shrink);
            Art.Join(edge,from+toward*.11f,end+toward*.11f,.085f*shrink);
            for(int j=0;j<sparks.Length;j++){
                float f=(j+.5f)/sparks.Length;
                Vector3 d=direction*(.6f+f*2)+Vector3.up*(j%2==0?1:-1)*(.3f+f);
                var p=sparks[j];
                p.position=Vector3.Lerp(from,to,f)+d*t-Vector3.up*t*t*.56f;
                p.rotation=Quaternion.LookRotation(d);
                p.localScale=new Vector3(.055f,.055f,.38f)*shrink;
            }
            yield return null;
        }
        foreach(var p in sparks)Destroy(p.gameObject);
        Destroy(edge.gameObject);Destroy(glow.gameObject);
    }
}
}
