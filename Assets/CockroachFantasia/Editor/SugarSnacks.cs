using UnityEngine;
using static UnityEngine.Mathf;

namespace CockroachFantasia.Editor
{
    public sealed partial class SugarImporter
    {
        private void Snacks()
        {
            Box(Toast,Vector3.zero,new(.94f,.82f,.94f),.14f);
            Box(Biscuit,new(0,.293f,0),new(.93f,.327f,.93f),.15f);
            for(int i=-2;i<=2;i++)
            for(int s=-1;s<=1;s+=2)
            {
                Ball(Honey,new(.169f*i,.02f,.423f*s),new(.102f,.406f,.09f),12);
                Ball(Honey,new(.423f*s,.02f,.169f*i),new(.09f,.406f,.102f),12);
            }
            for(int i=-1;i<=1;i++)
            for(int j=-1;j<=1;j++)
            {
                Ball(Oak,new(i*.233f,.449f,j*.233f),new(.044f,.023f,.044f),12);
                if(i!=0 && j!=0)
                    Box(White,new(i*.128f,.475f,j*.109f),new(.062f,.047f,.041f),.014f);
            }
            Finish("SmallFood");

            // Leave a central opening in each filleted face and inset four little wells.
            Box(Gold,Vector3.zero,Vector3.one,.07f,true);
            for(int face=0;face<6;face++)
            {
                var rotation=face<4?Quaternion.Euler(0,90*face,0):Quaternion.Euler(face==4?90:-90,0,0);
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                {
                    float r=i==j?.116f:.068f;
                    for(int ring=0;ring<=4;ring++)
                    {
                        for(int k=0;k<24;k++)
                        {
                            float a=Tau*k/24, x=Cos(a), y=Sin(a);
                            float size=ring switch {0=>0,1=>r*.68f,2=>r*.91f,3=>r,_=>.215f/Max(Abs(x),Abs(y))};
                            float depth=ring switch {0=>.105f,1=>.071f,2=>.013f,_=>0};
                            var normal=ring==1||ring==2?new Vector3(-x,-y,.62f):Vector3.forward;
                            Point(rotation*new Vector3(i*.215f+x*size,j*.215f+y*size,.5f-depth),
                                rotation*normal,ring<=1?Toast:ring==2?Honey:Gold);
                        }
                        if(ring>0) Stitch(24);
                    }
                }
            }
            Finish("MediumFood");

            for(int layer=0;layer<2;layer++)
            for(int j=0;j<=20;j++)
            {
                for(int i=0;i<48;i++)
                {
                    float a=Tau*i/48;
                    float t=layer==0?Tau*j/20:Lerp(-.06f-.63f*Pow(.5f+.5f*Sin(9*a+Cos(4*a)),4),PI+.16f,j/20f);
                    float b=layer==1 && j>0 && j<20?1.06f:1;
                    var d=Radial(a);
                    Point(d*(.323f+.172f*b*Cos(t))+Vector3.up*(.45f*b*Sin(t)),
                        d*Cos(t)+Vector3.up*(.382f*Sin(t)),layer==1?Pink:Toast);
                }
                if(j>0) Stitch(48);
            }
            int[] candy={Cream,Berry,Teal,Gold,Cocoa};
            for(int i=0;i<33;i++)
            {
                float a=Tau*i/33, t=PI/2+.65f*Sin(i*4);
                var center=Radial(a)*(.323f+.18f*Cos(t))+Vector3.up*(.48f*Sin(t));
                var offset=Radial(a+PI/2+.45f*Sin(i*3.7f))*.027f;
                Tube(candy[i%5],.014f,center-offset,center+offset);
            }
            Finish("LargeFood");
        }
    }
}
