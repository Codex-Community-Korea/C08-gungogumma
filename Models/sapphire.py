"""Export Unity's local-space smoke-test mesh as a portable glTF binary with PBR materials."""
import json
from collections import Counter
from pathlib import Path
from struct import pack, unpack

root = Path(__file__).resolve().parent
doc = dict(asset={"version":"2.0","generator":"Rune Smash / sapphire"},
           scene=0, scenes=[{"nodes":[0]}], nodes=[], meshes=[], accessors=[],
           materials=[], bufferViews=[], buffers=[])
data = bytearray()

def block(values):
    idx = len(doc["accessors"])
    start = len(data)
    for p in values:
        data.extend(pack("<3f", *p))
    doc["bufferViews"].append(dict(buffer=0,byteOffset=start,byteLength=len(data)-start,target=34962))
    doc["accessors"].append(dict(bufferView=idx,componentType=5126,type="VEC3",count=len(values),
                                  min=list(map(min,zip(*values))),max=list(map(max,zip(*values)))))
    return idx

for i,(name,color) in enumerate([
    ("Table",[.025,.68,.97]),("Crown",[.023,.41,.93]),("Pavilion",[.005,.27,.61]),
    ("Bevel",[.16,.79,1]),("Girdle",[.007,.095,.32]),("Cleavage",[.19,.92,1])]):
    doc["materials"].append(dict(name=name,pbrMetallicRoughness=dict(
        baseColorFactor=color+[1],metallicFactor=.19,roughnessFactor=.17),
        emissiveFactor=[v*.18 for v in color]))

with (root.parent.parent / "JewelMesh.bin").open("rb") as src:
    for mesh_id, name in enumerate(("Lozenge sapphire",)):
        count, = unpack("<i",src.read(4))
        groups = {}
        edges = Counter()
        assert count%3 == 0
        for j in range(count//3):
            tri = [unpack("<6fi",src.read(28)) for k in range(3)]
            pts = [tri[k][:3] for k in (0,2,1)]
            for a,b in zip(pts,pts[1:]+pts[:1]):
                edges[tuple(sorted((a,b)))] += 1
            verts,normals = groups.setdefault(tri[0][-1],([],[]))
            for k in (0,2,1):
                x,y,z,nx,ny,nz,grade = tri[k]
                verts.append((x,y,-z))
                normals.append((nx,ny,-nz))
        assert set(edges.values())=={2}, "Open edge on "+name
        prims = [dict(attributes=dict(POSITION=block(v),NORMAL=block(n)),material=kind)
                 for kind,(v,n) in sorted(groups.items())]
        doc["meshes"].append(dict(name=name,primitives=prims))
        doc["nodes"].append(dict(mesh=mesh_id,name=name))
        print(name, count//3,"triangles,",len(edges),"closed edges")
    assert not src.read()

doc["buffers"].append(dict(byteLength=len(data)))
header = json.dumps(doc,separators=(",",":")).encode("utf8")
header += b" "*(-len(header)%4)
with (root/"Sapphire.glb").open("wb") as out:
    out.write(pack("<4sIII4s",b"glTF",2,28+len(header)+len(data),len(header),b"JSON"))
    out.write(header)
    out.write(pack("<I4s",len(data),b"BIN\0"))
    out.write(data)
