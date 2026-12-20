using UnityEngine;
using UnityEngine.Rendering;
namespace RuneSmash {
public partial class Diorama {
    internal bool bypassLens;
    void OnEnable(){RenderPipelineManager.beginCameraRendering+=Focus;}
    void OnDisable(){RenderPipelineManager.beginCameraRendering-=Focus;}
    void Focus(ScriptableRenderContext context,Camera camera){
        Shader.SetGlobalVector("_ExhibitLens",Vector4.zero);
        if(camera==cam && Workshop && !bypassLens){ExhibitLens();return;}
        if(camera!=cam || !core || bypassLens){
            Shader.SetGlobalFloat("_LensEnabled",0);
            return;
        }
        Shader.SetGlobalFloat("_LensEnabled",1);
        var direction=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;
        Vector3 subject=won?goal:core.transform.position;
        Vector3 centre=level==0 && !toppling?Vector3.zero:subject;
        if(!won && level==2)centre.z=GateLane;
        float far=Mathf.Clamp(distance*.31f,12,35);
        Shader.SetGlobalVector("_LensPlane",new Vector4(direction.x,direction.z,Vector3.Dot(centre,direction),far));
        Shader.SetGlobalVector("_LensTarget",new Vector4(subject.x,subject.y,subject.z,won?4:2.8f));
        Vector3 a=Vector3.zero,b=Vector3.zero;
        float radius=0;
        if(!won && (mode==Mode.Aim || sling.busy)){
            a=sling.start;b=sling.forecast;radius=4+Mathf.Abs(a.x-b.x)*.052f;
        }else if(!won && level==1){a=hillPad;b=subject;radius=4;}
        else if(!won && level==2){a=new Vector3(-22,11,0);b=new Vector3(13,2,0);radius=5;}
        Shader.SetGlobalVector("_LensLineA",new Vector4(a.x,a.y,a.z,radius));
        Shader.SetGlobalVector("_LensLineB",new Vector4(b.x,b.y,b.z,0));
    }
}
}
