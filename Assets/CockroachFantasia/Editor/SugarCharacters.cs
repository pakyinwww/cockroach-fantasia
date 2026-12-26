using UnityEngine;
using static UnityEngine.Mathf;

namespace CockroachFantasia.Editor
{
    public sealed partial class SugarImporter
    {
        private static string Side(int s) => s<0?"Left":"Right";

        private void Roach()
        {
            Ball(Plum,new(0,.115f,-.049f),new(.155f,.095f,.241f),24);
            for (int s=-1;s<=1;s+=2)
            {
                Ball(Rust,new(.071f*s,.15f,-.107f),new(.079f,.074f,.19f),24,-s*17);
                var seam=new Vector3[12];
                for(int i=0;i<seam.Length;i++)
                {
                    float t=(i-6)*.129f;
                    seam[i]=new(s*(.071f+.021f*Cos(t)),.15f+.07f*Cos(t),-.107f+.19f*Sin(t));
                }
                Tube(Toast,.006f,seam);
                Ball(Honey,seam[9],Vector3.one*.009f,12);
                Tube(Cocoa,.012f,new Vector3(.045f*s,.11f,-.23f),new Vector3(.078f*s,.105f,-.318f));
            }
            Ball(Honey,new(0,.17f,.05f),new(.162f,.086f,.096f),24);
            Ball(Cocoa,new(0,.17f,.071f),new(.164f,.091f,.094f),24);
            Finish("Shell");

            Ball(Rust,new(0,.16f,.193f),new(.146f,.119f,.113f),24);
            Ball(Toast,new(0,.128f,.263f),new(.096f,.057f,.048f));
            for (int s=-1;s<=1;s+=2)
            {
                Ball(Cream,new(s*.063f,.205f,.267f),new(.064f,.076f,.052f),24);
                Ball(Ink,new(s*.057f,.205f,.299f),new(.044f,.057f,.031f),20);
                Ball(White,new(s*.057f-.012f,.23f,.324f),Vector3.one*.014f,12);
                Ball(Ice,new(s*.057f+.014f,.188f,.328f),Vector3.one*.006f,10);
                Ball(Coral,new(s*.097f,.137f,.273f),new(.026f,.012f,.01f),12);
            }
            Tube(Plum,.005f,new Vector3(-.032f,.131f,.307f),new Vector3(0,.116f,.31f),new Vector3(.032f,.131f,.307f));
            Finish("BugFace");

            for (int s=-1;s<=1;s+=2)
            {
                var arc=new Vector3[13];
                for(int i=0;i<arc.Length;i++)
                {
                    float t=i/12f;
                    arc[i]=new(s*.118f*t,.23f*Sin(t*1.95f),.115f*t*t-.05f*t);
                }
                Tube(Plum,.009f,arc);
                Ball(Honey,arc[^1],new(.019f,.024f,.019f));
                Finish("Feeler"+Side(s));
                for (int i=-1;i<=1;i++)
                {
                    var knee=new Vector3(s*.099f,.047f,i*.045f);
                    var foot=new Vector3(s*(.203f-Abs(i)*.027f),-.084f,i*.103f);
                    Tube(Cocoa,.021f,Vector3.zero,knee);
                    Tube(Plum,.014f,knee,foot);
                    Ball(Rust,knee,Vector3.one*.023f,12);
                    Ball(Cocoa,foot,new(.034f,.016f,.026f),12);
                    Finish("Leg"+Side(s)+(i+2));
                }
            }
        }

        private void Chef()
        {
            Ball(White,new(0,.994f,0),new(.385f,.421f,.292f),24);
            Ball(Navy,new(0,.656f,0),new(.355f,.214f,.27f),24);
            Ball(Red,new(0,1.344f,0),new(.25f,.089f,.232f));
            Ball(Berry,new(0,1.304f,.222f),new(.066f,.078f,.052f));
            for(int s=-1;s<=1;s+=2)
            {
                Tube(White,.123f,new Vector3(s*.266f,1.212f,0),new Vector3(s*.431f,1.036f,.072f));
                var elbow=new Vector3(s*.437f,1.008f,.082f);
                var hand=s>0?new Vector3(.3f,1.335f,.502f):new Vector3(-.465f,.785f,.19f);
                Tube(Peach,.086f,elbow,Vector3.Lerp(elbow,hand,.46f),hand);
                Ball(Ice,elbow,new(.135f,.081f,.128f),16,s*18);
                Ball(Peach,hand,new(.111f,.114f,.11f));
                Ball(Peach,hand+new Vector3(-s*.082f,.045f,.048f),Vector3.one*.053f);
            }
            Finish("Jacket");

            Ball(Teal,new(0,.85f,.047f),new(.382f,.357f,.276f),24);
            Box(Teal,new(0,1.076f,.267f),new(.404f,.36f,.075f),.036f);
            for(int s=-1;s<=1;s+=2)
            {
                Tube(Teal,.041f,new Vector3(s*.157f,1.16f,.256f),new Vector3(s*.204f,1.326f,.119f),
                    new Vector3(s*.216f,1.336f,-.094f),new Vector3(s*.14f,.883f,-.268f));
                Ball(Gold,new(s*.156f,1.193f,.307f),new(.025f,.025f,.012f));
            }
            Box(Navy,new(0,.839f,.315f),new(.272f,.18f,.045f),.022f);
            Box(Mint,new(0,.916f,.337f),new(.28f,.03f,.019f));
            Ball(Red,new(0,.825f,.339f),new(.046f,.04f,.013f));
            Ball(Lime,new(.017f,.866f,.34f),new(.024f,.01f,.009f),12,30);
            Finish("Bib");

            Tube(Navy,.133f,new Vector3(0,0,0),new Vector3(0,-.352f,0));
            Box(Plum,new(0,-.465f,.052f),new(.283f,.159f,.391f),.077f);
            Box(Walnut,new(0,-.55f,.052f),new(.29f,.06f,.4f));
            Box(Toast,new(0,-.389f,.147f),new(.223f,.041f,.061f));
            Finish("Boot");

            Ball(Cocoa,new(0,1.626f,-.055f),new(.327f,.322f,.298f),28);
            Ball(Peach,new(0,1.585f,.044f),new(.316f,.288f,.287f),32);
            for(int s=-1;s<=1;s+=2)
            {
                Ball(Peach,new(s*.306f,1.568f,.02f),new(.071f,.092f,.064f));
                Ball(Coral,new(s*.338f,1.57f,.065f),new(.029f,.05f,.018f));
                Ball(Cocoa,new(s*.264f,1.711f,.128f),new(.062f,.123f,.077f),16,s*14);
                Ball(Ink,new(s*.115f,1.622f,.306f),new(.033f,.051f,.022f));
                Ball(White,new(s*.115f-.009f,1.64f,.325f),Vector3.one*.009f,10);
                Ball(Cocoa,new(s*.116f,1.714f,.277f),new(.067f,.021f,.017f),16,s*12);
                Ball(Coral,new(s*.194f,1.555f,.265f),new(.052f,.025f,.014f));
                Ball(Plum,new(s*.075f,1.482f,.301f),new(.096f,.044f,.048f),20,s*12);
            }
            Ball(Rust,new(0,1.423f,.277f),new(.07f,.029f,.015f));
            Ball(Biscuit,new(0,1.546f,.329f),new(.084f,.062f,.07f));
            Turn(White,new(0,1.772f,0),(0,0),(.31f,0),(.326f,.026f),(.336f,.155f),(.31f,.183f),(0,.183f));
            Turn(Ice,new(0,1.798f,0),(.327f,0),(.329f,.021f));
            for(int i=0;i<8;i++)
                Ball(White,new Vector3(0,1.977f,0)+Radial(Tau*i/8)*.22f,new(.177f,.166f,.177f),20);
            Ball(White,new(0,2.028f,0),new(.271f,.183f,.271f),24);
            Finish("ChefFace");

            Tube(Teal,.023f,new Vector3(0,0,-.11f),new Vector3(0,0,.434f));
            for(int i=0;i<5;i++)
                Ball(i==4?Gold:Navy,new(0,0,-.095f+i*.043f),new(.034f,.034f,.028f),12);
            var rim=new Vector3[41];
            for(int i=0;i<=40;i++) rim[i]=new(.201f*Cos(Tau*i/40),0,.629f+.224f*Sin(Tau*i/40));
            Tube(Berry,.024f,rim);
            for(int i=-4;i<=4;i++)
            {
                float t=i*.204f, v=Sqrt(1-t*t);
                Tube(Coral,.007f,new Vector3(t*.201f,0,.629f-v*.224f),new Vector3(t*.201f,0,.629f+v*.224f));
                Tube(Red,.007f,new Vector3(-v*.201f,0,.629f+t*.224f),new Vector3(v*.201f,0,.629f+t*.224f));
            }
            Ball(Gold,new(0,0,.404f),new(.049f,.032f,.046f));
            Finish("Swatter");
        }
    }
}
