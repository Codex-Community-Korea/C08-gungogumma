"""Build the same original geometry for the Unity rig and the standalone GLB."""
import json, math, struct
from pathlib import Path
import numpy as np
from collections import defaultdict

ROOT=Path(__file__).resolve().parent
OUT=ROOT.parent/'Assets/Resources'
OUT.mkdir(exist_ok=True,parents=True)
P=math.pi
v=lambda *x: np.array(x,dtype=float)
def unit(a):return a/np.linalg.norm(a)
palette=dict(oak='9f4526',grain='dd7841',leather='502232',brass='ed9b39',gold='ffda73',
             blue='124253',jade='19ccb7',light='a1fff3',iron='25304c',cord='f79e26',silver='d1e7eb')
shapes=defaultdict(list)
group='frame'
def tri(c,a,b,d):
    if np.linalg.norm(np.cross(b-a,d-a))>1e-8:shapes[group,c].append([a,b,d])
def tube(c,a,b,r,s=None,n=12,flat=1):
    a,b=v(*a),v(*b); axis=unit(b-a)
    u=unit(np.cross(axis,v(0,0,1) if abs(axis[2])<.9 else v(0,1,0)))
    w=np.cross(axis,u)*flat
    def ring(p,size):return [p+size*(u*math.cos(i*2*P/n)+w*math.sin(i*2*P/n)) for i in range(n)]
    A,B=ring(a,r),ring(b,r if s is None else s)
    for i in range(n):
        j=(i+1)%n
        tri(c,A[i],A[j],B[j]);tri(c,A[i],B[j],B[i])
        tri(c,a,A[j],A[i]);tri(c,b,B[i],B[j])
def post(c,h,k,r,s=None,n=16):tube(c,(0,h,0),(0,k,0),r,s,n)
def disc(c,x,y,z,r,thick,n=10):tube(c,(x,y,z-thick/2),(x,y,z+thick/2),r,n=n)
def path(c,points,r,n=8):
    for a,b in zip(points,points[1:]):tube(c,a,b,r,n=n)
for c,h,k,r,s in [('iron',0,.11,.67,.71),('brass',.11,.18,.72,.67),('blue',.18,.3,.66,.48),
                 ('gold',.3,.34,.5,.48),('oak',.34,.48,.43,.28),('brass',.47,.55,.32,.32),
                 ('leather',.55,1.21,.236,.224),('brass',1.15,1.27,.28,.3),('oak',1.26,1.6,.29,.32)]:
    post(c,h,k,r,s)
for i in range(6):
    post('blue',.55+i*.101,.633+i*.101,.247,.252)
post('jade',.67,.71,.255)
for i in range(12):
    x,z=.565*np.sin(i*P/6),.565*np.cos(i*P/6)
    tube('jade',(x,.208,z),(x,.275,z),.042,n=5)
for k in [-1,1]:
    q=[]
    for i in range(11):
        t=i/10
        q.append(v(k*(.073+1.03*(1-(1-t)**2.3)),1.35+.48*t+.96*t*t,0))
    for i,(a,b) in enumerate(zip(q,q[1:])):
        tube('oak',a-.046*unit(b-a),b+.046*unit(b-a),.225-.006*i,.22-.006*i,n=10)
    for side in [-1,1]:
        path('brass',[x+v(0,0,side*(.208-.006*i)) for i,x in enumerate(q)],.046)
        path('grain',[x+v(k*.099,-.018,side*(.172-.006*i)) for i,x in enumerate(q)],.022,5)
    x=k*1.1
    for h,y,r,c in [(2.48,2.55,.211,'gold'),(2.55,2.82,.20,'blue'),(2.82,2.9,.232,'brass'),(2.91,3,.213,'gold')]:
        tube(c,(x,h,0),(x,y,0),r)
    for y in [2.62,2.72]:tube('jade',(x,y,0),(x,y+.034,0),.206)
    tube('blue',(x,3,0),(x,3.16,0),.18,.098,8)
    tube('jade',(x,3.16,0),(x,3.32,0),.115,0,5)
    disc('brass',x,2.87,0,.173,.48)
    disc('iron',x,2.87,0,.118,.52)
    disc('gold',x,2.87,0,.065,.55)
    for side in [-1,1]:
        path('gold',[v(k*.56,1.59,side*.2),v(k*.48,1.96,side*.18),v(k*.18,1.77,side*.2)],.045)
disc('brass',0,1.51,0,.43,.55,8)
disc('gold',0,1.51,0,.365,.59,8)
disc('blue',0,1.51,0,.314,.62,8)
for k in [-1,1]:
    tube('jade',(0,1.51,k*.31),(0,1.51,k*.446),.26,0,4)
    path('light',[v(-.087,1.52,k*.407),v(0,1.61,k*.403),v(.087,1.52,k*.407)],.018,5)

group='spear'
def rod(c,a,b,r,s=None,n=10):tube(c,(0,0,a),(0,0,b),r,s,n)
rod('oak',0,2.2,.065)
rod('blue',.12,.66,.08)
for z in [.01,.15,.29,.43,.57,1.78,2,2.15]:rod('gold',z,z+.055,.091)
rod('blue',1.85,2.18,.097)
rod('brass',2.15,2.42,.14,.285,4)
rod('gold',2.42,3.12,.285,0,4)
rod('jade',2.27,2.49,.12,.235,4)
for k in [-1,1]:
    path('light',[v(0,k*.29,2.42),v(0,k*.014,3.1)],.019)
    for j in [-1,1]:
        a,b,c=v(0,0,.07),v(k*.235,j*.1,.02),v(0,0,.62)
        tri('jade',a,b,c);tri('jade',a,c,b)
group='pouch'
rod('leather',-.13,.015,.17,.133)
rod('gold',-.155,-.105,.152)
# The rig rotates these local parts independently. GLB is the fully drawn pose.
def export():
    global group
    items=[]
    for (name,color),faces in shapes.items():
        items.append(dict(part=name,color=palette[color],xyz=np.round(faces,5).flatten().tolist()))
    (OUT/'RuneFork.json').write_text(json.dumps(dict(parts=items),separators=(',',':')))
    group='bands'
    for sign in [-1,1]:
        for dy in [-.034,.034]:tube('cord',(sign*1.1,2.87+dy,-.26),(0,2.87+dy,-1.92),.032,n=8)
    buf=bytearray()
    gl=dict(asset=dict(version="2.0",generator="Rune Smash / forge"),scene=0,scenes=[dict(nodes=[])],
            nodes=[],meshes=[],accessors=[],bufferViews=[],buffers=[],materials=[])
    def array(a):
        a=np.array(a,dtype='<f4')
        gl['bufferViews'].append(dict(buffer=0,byteOffset=len(buf),byteLength=a.nbytes))
        buf.extend(a.tobytes())
        gl['accessors'].append(dict(bufferView=len(gl['bufferViews'])-1,componentType=5126,count=len(a),type='VEC3',min=a.min(0).tolist(),max=a.max(0).tolist()))
        return len(gl['accessors'])-1
    for c,rgb in palette.items():
        gl['materials'].append(dict(name=c,pbrMetallicRoughness=dict(baseColorFactor=[(n/255)**2.2 for n in bytes.fromhex(rgb)]+[1],metallicFactor=.38 if c in ['gold','brass'] else .03,roughnessFactor=.38)))
    for name in ['frame','pouch','spear','bands']:
        primitives=[]
        for (part,c),faces in shapes.items():
            if part!=name:continue
            f=np.array(faces)
            normals=np.cross(f[:,1]-f[:,0],f[:,2]-f[:,0])
            normals/=np.linalg.norm(normals,axis=1)[:,None]
            primitives.append(dict(attributes=dict(POSITION=array(f.reshape(-1,3)),NORMAL=array(np.repeat(normals,3,axis=0))),material=list(palette).index(c)))
        gl['scenes'][0]['nodes'].append(len(gl['nodes']))
        gl['nodes'].append(dict(name=name,mesh=len(gl['meshes']),translation=[0,2.87,-1.86] if name in ['pouch','spear'] else [0,0,0]))
        gl['meshes'].append(dict(name=name,primitives=primitives))
    gl['buffers']=[dict(byteLength=len(buf))]
    data=json.dumps(gl,separators=(',',':')).encode()
    data+=b' '*(-len(data)%4)
    (ROOT/'RuneFork.glb').write_bytes(struct.pack('<4s4I',b'glTF',2,28+len(data)+len(buf),len(data),0x4e4f534a)+data+struct.pack('<I4s',len(buf),b'BIN\0')+buf)
if __name__=='__main__':export()
