using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RuneSmash {
    // One owner per bonus scene. No input, mana, physics or win-state dependencies.
    public sealed class MeteorVisuals : IDisposable {
        [Serializable] sealed class Part {
            public string color = "";
            public float[] emission = null;
            public float[] xyz = null;
        }
        [Serializable] sealed class Shape { public Part[] parts = null; }
        readonly Mesh heavy, lite;
        readonly Material lava;

        public MeteorVisuals() {
            var shader = Resources.Load<Shader>("MeteorLava");
            if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing or unsupported MeteorLava shader");
            try {
                heavy = Load("RuneMeteor");
                lite = Load("RuneMeteorLite");
                lava = new Material(shader) { name="Meteor lava" };
            } catch { Dispose(); throw; }
        }
        static Mesh Load(string key) {
            var file = Resources.Load<TextAsset>(key);
            if (!file) throw new InvalidOperationException("Missing " + key + ".json");
            var shape = JsonUtility.FromJson<Shape>(file.text);
            var points = new List<Vector3>();
            var colors = new List<Color32>();
            var glow = new List<Vector3>();
            var indices = new List<int>();
            foreach (var part in shape.parts) {
                if (part.xyz.Length % 9 != 0 || part.emission.Length != 3 ||
                    !ColorUtility.TryParseHtmlString("#"+part.color, out var rgb))
                    throw new InvalidOperationException("Bad material or triangle in " + key);
                var e = new Vector3(part.emission[0], part.emission[1], part.emission[2]);
                for (int i=0; i<part.xyz.Length; i+=9) {
                    int start = points.Count;
                    // Mirror Z and reverse winding to bring the glTF geometry into Unity.
                    for (int j=i; j<i+9; j+=3) {
                        points.Add(new Vector3(part.xyz[j],part.xyz[j+1],-part.xyz[j+2]));
                        colors.Add(rgb);
                        glow.Add(e);
                    }
                    indices.Add(start); indices.Add(start+2); indices.Add(start+1);
                }
            }
            var mesh = new Mesh { name=key };
            mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetUVs(1,glow);
            mesh.SetTriangles(indices,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }
        // Pass an independent visual child with a unit-scale parent, never the collision root.
        public void Bind(GameObject visual, float radius, bool large) {
            if (!visual || radius<=0) throw new ArgumentException("Visual and positive radius required");
            if (!lava) throw new ObjectDisposedException(nameof(MeteorVisuals));
            if(!visual.TryGetComponent<MeshFilter>(out var filter))filter=visual.AddComponent<MeshFilter>();
            if(!visual.TryGetComponent<MeshRenderer>(out var renderer))renderer=visual.AddComponent<MeshRenderer>();
            filter.sharedMesh = large ? heavy : lite;
            renderer.sharedMaterial = lava;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            visual.transform.localScale = Vector3.one * radius;
        }
        public void Dispose() {
            if (heavy) UnityEngine.Object.Destroy(heavy);
            if (lite) UnityEngine.Object.Destroy(lite);
            if (lava) UnityEngine.Object.Destroy(lava);
        }
    }
}
