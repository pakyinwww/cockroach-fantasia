using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using static UnityEngine.Mathf;

namespace CockroachFantasia.Editor
{
    // Each rigid piece is a single mesh. Constant UVs sample swatches on a shared URP material.
    [ScriptedImporter(4, "kitchenart")]
    public sealed partial class SugarImporter : ScriptedImporter
    {
        private const int Ink=0, Plum=1, Cocoa=2, Rust=3, Toast=4, Honey=5, Gold=6, Cream=7, White=8,
            Navy=9, Blue=10, Teal=11, Mint=12, Ice=13, Red=14, Coral=15, Pink=16, Berry=17,
            Walnut=18, Oak=19, Biscuit=20, Peach=21, Steel=22, Slate=23, Smoke=24, Lime=25, Leaf=26;
        private const float Tau = 2 * PI;
        private readonly List<Vector3> vertices = new();
        private readonly List<Vector3> normals = new();
        private readonly List<Vector2> uv = new();
        private readonly List<int> triangles = new();
        private AssetImportContext context;
        private int width;

        public override void OnImportAsset(AssetImportContext ctx)
        {
            context = ctx;
            var swatches = File.ReadAllText(ctx.assetPath).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            width = swatches.Length;
            var texture = new Texture2D(width, 1, TextureFormat.RGBA32, false)
                { name = "Glaze", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int i=0; i<width; i++)
            {
                if (!ColorUtility.TryParseHtmlString("#" + swatches[i], out var color))
                    throw new FormatException(swatches[i]);
                texture.SetPixel(i, 0, color);
            }
            texture.Apply();
            ctx.AddObjectToAsset("Glaze", texture);
            // On a clean import the URP shaders may not yet be registered with Shader.Find.
            const string lit = "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader";
            ctx.DependsOnArtifact(lit);
            var material = new Material(AssetDatabase.LoadAssetAtPath<Shader>(lit)) { name = "Sugar" };
            material.SetTexture("_BaseMap", texture);
            material.SetFloat("_Smoothness", .31f);
            ctx.AddObjectToAsset("Sugar", material);
            ctx.SetMainObject(material);
            Roach();
            Chef();
            Snacks();
            Kitchen();

            // Neutral ceramic shaker takes the diagnostic player tint.
            Turn(White,Vector3.zero,(0,-1),(.35f,-1),(.452f,-.912f),(.484f,-.788f),(.453f,.22f),
                (.334f,.53f),(.332f,.65f),(0,.65f));
            Turn(Steel,Vector3.zero,(.31f,.592f),(.376f,.64f),(.37f,.77f),(.292f,.909f),(.154f,.972f),(0,.99f));
            for(int i=0;i<6;i++)
                Ball(Ink,Radial(Tau*i/6)*.184f+Vector3.up*.959f,new(.036f,.021f,.036f),10);
            for(int s=-1;s<=1;s+=2)
                Ball(Ink,new(.158f*s,.055f,.432f),new(.052f,.086f,.037f));
            Tube(Ink,.019f,new Vector3(-.08f,-.107f,.464f),new Vector3(0,-.151f,.47f),new Vector3(.08f,-.107f,.464f));
            Finish("Shaker");
        }

        private void Finish(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            context.AddObjectToAsset(name, mesh);
            vertices.Clear();
            normals.Clear();
            uv.Clear();
            triangles.Clear();
        }

        private void Point(Vector3 position, Vector3 normal, int color)
        {
            vertices.Add(position);
            normals.Add(normal.normalized);
            uv.Add(new Vector2((color+.5f)/width, .5f));
        }

        private void Quad(int a,int b,int c,int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(c); triangles.Add(d); triangles.Add(a);
        }

        // Join adjacent rings, with shared vertices across the seam.
        private void Stitch(int count)
        {
            int start = vertices.Count - count*2;
            for (int i=0; i<count; i++)
            {
                int a=start+i, b=start+(i+1)%count;
                Quad(a,a+count,b+count,b);
            }
        }

        private static Vector3 Radial(float angle) => new(Cos(angle),0,Sin(angle));

        private void Ball(int color, Vector3 center, Vector3 radius, int count=16, float roll=0)
        {
            var rotation = Quaternion.AngleAxis(roll, Vector3.forward);
            for (int j=0; j<=count/2; j++)
            {
                float t=Tau*j/count-PI/2;
                for (int i=0; i<count; i++)
                {
                    var n=Radial(Tau*i/count)*Cos(t)+Vector3.up*Sin(t);
                    Point(center+rotation*Vector3.Scale(n,radius),
                        rotation*new Vector3(n.x/radius.x,n.y/radius.y,n.z/radius.z),color);
                }
                if (j>0) Stitch(count);
            }
        }

        // A turned profile runs from bottom to top, then inward for hollow vessels.
        private void Turn(int color, Vector3 center, params (float radius,float height)[] profile)
        {
            const int count=32;
            for (int j=1; j<profile.Length; j++)
            {
                var (r,y)=profile[j-1];
                var (s,h)=profile[j];
                for (int k=0;k<2;k++)
                for (int i=0;i<count;i++)
                {
                    var d=Radial(Tau*i/count);
                    Point(center+d*(k==0?r:s)+Vector3.up*(k==0?y:h), d*(h-y)+Vector3.up*(r-s),color);
                }
                Stitch(count);
            }
        }

        private void Tube(int color,float radius,params Vector3[] path)
        {
            Vector3 u=Vector3.zero;
            for (int j=0;j<path.Length;j++)
            {
                var tangent=(path[Min(j+1,path.Length-1)]-path[Max(j-1,0)]).normalized;
                if (j==0) u=Abs(tangent.z)<.9f?Vector3.forward:Vector3.right;
                u=Vector3.ProjectOnPlane(u,tangent).normalized;
                var v=Vector3.Cross(u,tangent);
                for (int i=0;i<10;i++)
                {
                    var n=u*Cos(Tau*i/10)+v*Sin(Tau*i/10);
                    Point(path[j]+n*radius,n,color);
                }
                if (j>0) Stitch(10);
            }
            Ball(color,path[0],Vector3.one*radius,8);
            Ball(color,path[^1],Vector3.one*radius,8);
        }

        // Project a subdivided box onto a smaller core plus a constant-radius fillet.
        private void Box(int color, Vector3 center, Vector3 size, float bevel=.025f, bool openFaces=false)
        {
            var half=size*.5f;
            bevel=Min(bevel,Min(half.x,Min(half.y,half.z))*.98f);
            var core=half-Vector3.one*bevel;
            for (int axis=0;axis<3;axis++)
            for (int sign=-1;sign<=1;sign+=2)
            {
                int x=(axis+1)%3, y=(axis+2)%3;
                int steps=bevel>0?5:1;
                float Coord(int i,int a) => i==0?-half[a]:i==steps?half[a]:
                    (i<3?-1:1)*(core[a]+(i==1||i==4?bevel*.5f:0));
                for (int j=0;j<=steps;j++)
                for (int i=0;i<=steps;i++)
                {
                    var p=Vector3.zero;
                    p[axis]=half[axis]*sign;
                    p[x]=Coord(i,x)*sign;
                    p[y]=Coord(j,y);
                    var inner=Vector3.Max(-core,Vector3.Min(core,p));
                    var n=(p-inner).normalized;
                    if (bevel==0) n[axis]=sign;
                    Point(center+inner+n*bevel,n,color);
                    int k=vertices.Count-1;
                    if (openFaces && i==3 && j==3) continue;
                    if (i>0 && j>0) Quad(k-steps-2,k-steps-1,k,k-1);
                }
            }
        }
    }
}
