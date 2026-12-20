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
        if(hillMesh)Destroy(hillMesh);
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
    IEnumerator CoreGlimmer(){
        var glints=new Transform[5];
        for(int i=0;i<glints.Length;i++){
            var pivot=glints[i]=new GameObject("Glimmer").transform;
            pivot.SetParent(transform);
            string tint=i%2==0?"FFF6A1":"4DFFED";
            Art.Part(pivot,"Flash",PrimitiveType.Sphere,tint).localScale=new Vector3(.095f,.54f,.085f);
            Art.Part(pivot,"Flash",PrimitiveType.Sphere,tint).localScale=new Vector3(.4f,.083f,.085f);
        }
        while(core && !won){
            for(int i=0;i<glints.Length;i++){
                float t=Time.time*1.42f+i*.4f;
                float a=Time.time*.83f+i*2.4f;
                var p=glints[i];
                p.rotation=cam.transform.rotation*Quaternion.Euler(0,0,12*Mathf.Sin(t*3));
                p.position=core.transform.position+cam.transform.rotation*
                    new Vector3(.68f*Mathf.Cos(a),.69f*Mathf.Sin(a)+.12f,-.14f);
                p.localScale=Vector3.one*Mathf.Pow(Mathf.Abs(Mathf.Sin(t*Mathf.PI)),5)*1.3f;
            }
            yield return null;
        }
        foreach(var glint in glints)Destroy(glint.gameObject);
    }
    IEnumerator Puncture(Vector3 entry,Vector3 exit,Vector3 axis,float power){
        var flash=Art.Part(transform,"Flash",PrimitiveType.Sphere,"FFF6A1");
        flash.position=entry-axis*.045f;
        float radius=Balance.BoreRadius(power);
        var ripple=flash.gameObject.AddComponent<LineRenderer>();
        ripple.sharedMaterial=Art.Paint("FFC54A");
        ripple.useWorldSpace=true;ripple.loop=true;ripple.positionCount=28;
        ripple.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var spin=Quaternion.LookRotation(axis);
        var rays=new Vector3[ripple.positionCount];
        for(int i=0;i<rays.Length;i++){
            float a=i*Mathf.PI*2/rays.Length;
            rays[i]=spin*new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
        }
        var chips=new Transform[30];
        var jets=new Vector3[chips.Length];
        var grain=level==3?"B3D3CF":level==2?"CDAEAB":"FAD699";
        for(int i=0;i<6;i++){
            Vector3 side=rays[i*4];
            var stone=Art.Part(transform,"Spall",PrimitiveType.Cube,grain,true);
            stone.gameObject.layer=2;
            stone.position=exit+axis*.28f+side*radius*.51f;
            stone.localScale=new Vector3(.33f,.21f,.26f)*Random.Range(.67f,1.13f);
            var body=stone.gameObject.AddComponent<Rigidbody>();
            body.mass=.065f;
            body.linearVelocity=axis*(2.6f+power*4)+side*Random.Range(1.4f,4.1f)+Vector3.up*1.8f;
            body.angularVelocity=Random.onUnitSphere*9;
            Destroy(stone.gameObject,1.65f);
        }
        for(int i=0;i<chips.Length;i++){
            chips[i]=Art.Part(transform,"Chip",PrimitiveType.Cube,i%4==0?"FFC54A":grain);
            Vector3 spread=Vector3.ProjectOnPlane(Random.onUnitSphere,axis);
            jets[i]=spread*Random.Range(1.1f,2.35f)+axis*(i<12?-.95f:Random.Range(1.25f,3.15f))*(.6f+power*.5f);
            chips[i].rotation=Quaternion.LookRotation(jets[i]);
        }
        for(float t=0;t<1;t+=Time.deltaTime/.41f){
            float pulse=Mathf.Clamp01(t*1.8f);
            flash.localScale=Vector3.one*(radius*1.9f*Mathf.Clamp01(1-t*3.4f));
            ripple.startWidth=ripple.endWidth=.115f*(1-pulse);
            for(int j=0;j<rays.Length;j++)
                ripple.SetPosition(j,entry-axis*.15f+rays[j]*radius*(.54f+1.75f*pulse));
            for(int i=0;i<chips.Length;i++){
                float f=i<12?t:Mathf.Clamp01((t-.08f)/.92f);
                chips[i].position=(i<12?entry:exit)+jets[i]*f-Vector3.up*f*f*.78f;
                chips[i].localScale=new Vector3(.145f,.13f,i%4==0?.65f:.23f)*(1-f);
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
