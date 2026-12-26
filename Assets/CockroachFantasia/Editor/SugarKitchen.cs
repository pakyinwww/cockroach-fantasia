using UnityEngine;
using static UnityEngine.Mathf;

namespace CockroachFantasia.Editor
{
    public sealed partial class SugarImporter
    {
        // Model in metres, then undo the layout's nonuniform collider scale.
        private void Fixture(string name,Vector3 scale)
        {
            for(int i=0;i<vertices.Count;i++)
            {
                var p=vertices[i];
                vertices[i]=new(p.x/scale.x,p.y/scale.y,p.z/scale.z);
                normals[i]=Vector3.Scale(normals[i],scale).normalized;
            }
            Finish(name);
        }

        private void Kitchen()
        {
            Box(Slate,new(0,-.02f,0),new(18,.46f,14),0);
            for(int i=0;i<18;i++)
            for(int j=0;j<14;j++)
                Box((i+j)%2==0?Cream:Ice,new(i-8.5f,.23f,j-6.5f),new(.991f,.04f,.991f),0);
            Fixture("Floor",new(18,.5f,14));

            Wall("EndWall",18,false);
            Wall("SideWall",14,true);
            Cabinet("Sight_Blocker_A",new(2.5f,2.3f,2.3f),Teal);
            Cabinet("Sight_Blocker_B",new(2.2f,1.8f,3.3f),Red);
            Cabinet("Low_Cover",new(2.2f,.7f,1.1f),Oak);
            Worktop("Counter_Left",new(5.4f,.45f,2.4f));
            Worktop("Counter_Right",new(8.7f,.45f,2.4f));
            Worktop("Tunnel_Roof",new(5.2f,.22f,1.8f));
            Panel("Tunnel_Back",new(5.2f,.8f,.18f),Blue);
            Panel("TunnelPier",new(.18f,.8f,1.8f),Teal);
            Panel("Nest_Left_Wall",new(.3f,.64f,2.8f),Walnut);
            Panel("Human_Stop_Lintel",new(.55f,.18f,.3f),Toast);
            Box(Walnut,Vector3.zero,new(1.55f,.64f,.3f));
            for(int i=-2;i<=2;i++)
            {
                Box(Oak,new(i*.3f,0,-.143f),new(.293f,.62f,.047f));
                Ball(Honey,new(i*.3f,.194f,-.165f),new(.035f,.035f,.018f),10);
            }
            Fixture("Jamb",new(1.55f,.64f,.3f));
            Box(Berry,Vector3.zero,new(4.2f,.24f,2.2f),.078f);
            for(int i=-8;i<=8;i++)
                Box(i%2==0?Red:Cream,new(i*.24f,-.01f,-1.08f),new(.241f,.252f,.15f),.065f);
            Fixture("Nest_Ceiling",new(4.2f,.24f,2.2f));
            Box(Walnut,new(0,-.018f,0),new(1.2f,.184f,4.3f));
            for(int i=-6;i<=6;i++)
                Box(i%2==0?Biscuit:Oak,new(0,.081f,.328f*i),new(1.17f,.058f,.323f));
            for(int s=-1;s<=1;s+=2)
                Box(Honey,new(s*.55f,.104f,0),new(.062f,.024f,4.26f));
            Fixture("Ramp",new(1.2f,.22f,4.3f));
            Tableware();
            Box(Oak,new(0,2.36f,6.62f),new(5.4f,.104f,.42f));
            for(int i=-4;i<=4;i++)
            {
                var p=new Vector3(i*.548f,2.41f,6.624f);
                float h=.42f+.103f*(i*i%3);
                Turn(i%3==0?Teal:i%2==0?Red:Cream,p,(0,0),(.16f,0),(.19f,.038f),(.19f,h),(.15f,h+.045f));
                Turn(Walnut,p,(.153f,h+.034f),(.178f,h+.049f),(.178f,h+.099f),(0,h+.099f));
                Box(Honey,p+new Vector3(0,h*.51f,-.184f),new(.194f,.126f,.025f));
            }
            WallDetails();
            Finish("Pantry");
        }

        private void WallDetails()
        {
            // Wall clock, egg plaque and overhead cupboards.
            for (int s=-1;s<=1;s+=2)
            {
                var p=new Vector3(5.65f*s,2.9f,6.72f);
                Ball(Red,p,new(.666f,.666f,.12f),32);
                Ball(Cream,p+Vector3.back*.078f,new(.578f,.578f,.088f),32);
                if (s<0) Egg(p);
                else Clock(p);
                for(int i=-1;i<=1;i++)
                {
                    float x=4.84f*s+i*1.27f;
                    Box(Teal,new(x,2.92f,-6.654f),new(1.26f,1.55f,.27f),.054f);
                    Box(Mint,new(x,2.92f,-6.488f),new(1.125f,1.414f,.084f));
                    Ball(Honey,new(x+.398f,2.455f,-6.434f),Vector3.one*.072f);
                }
                // Brackets run from the back of each worktop to the tiled wall.
                for(int i=-1;i<=1;i++)
                {
                    float x=s<0?-5.9f+i*2.21f:3.2f+i*3.8f;
                    Box(Blue,new(x,1.182f,-6.317f),new(.162f,.164f,1.024f));
                    Tube(Blue,.064f,new Vector3(x,.624f,-6.756f),new Vector3(x,1.138f,-6.055f));
                }
            }
            Box(Cream,new(0,2.8f,-6.69f),new(4.46f,1.85f,.165f));
            for(int i=-1;i<=1;i++)
            {
                float x=1.42f*i;
                Box(Mint,new(x,2.8f,-6.574f),new(1.325f,1.649f,.074f));
                Box(White,new(x,2.83f,-6.526f),new(1.366f,.072f,.065f));
                Box(White,new(x,2.8f,-6.526f),new(.071f,1.71f,.065f));
            }
            Box(Oak,new(0,1.925f,-6.47f),new(4.69f,.142f,.562f));
        }

        private void Egg(Vector3 p)
        {
            Ball(White,p+Vector3.back*.16f,new(.412f,.347f,.064f),24,28);
            Ball(Honey,p+Vector3.back*.211f,new(.186f,.185f,.112f),24);
            Ball(Cream,p+new Vector3(.066f,.062f,-.304f),Vector3.one*.032f);
        }

        private void Clock(Vector3 p)
        {
                for(int i=0;i<12;i++)
                {
                    float t=Tau*i/12;
                    Ball(Navy,p+new Vector3(Cos(t)*.483f,Sin(t)*.483f,-.134f),Vector3.one*.035f,10);
                }
                Tube(Navy,.028f,p+new Vector3(-.226f,.154f,-.17f),p+Vector3.back*.17f,
                    p+new Vector3(.186f,.328f,-.17f));
                Ball(Honey,p+Vector3.back*.19f,Vector3.one*.06f);
        }

        private void Wall(string name,int width,bool side)
        {
            Vector3 Align(Vector3 value) => side?new(value.z,value.y,value.x):value;
            var size=Align(new(width,4,.35f));
            Box(Ice,Vector3.zero,size,0);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<4;j++)
                for(int i=0;i<width;i++)
                    Box(j==3 && i%3==1?Mint:Cream,Align(new(i+.5f-width*.5f,-1.75f+.5f*j,.18f*s)),
                        Align(new(.983f,.48f,.028f)),0);
                Box(Teal,Align(new(0,.043f,.191f*s)),Align(new(width,.1f,.064f)));
                Box(Navy,Align(new(0,-1.88f,.203f*s)),Align(new(width,.24f,.084f)));
                Box(Mint,Align(new(0,1.87f,.19f*s)),Align(new(width,.22f,.089f)));
            }
            Fixture(name,size);
        }

        private void Cabinet(string name,Vector3 size,int paint)
        {
            float w=size.x,h=size.y,d=size.z;
            Box(Navy,new(0,-h*.5f+.09f,0),new(w-.17f,.18f,d-.17f));
            Box(paint,new(0,.016f,0),new(w-.09f,h-.246f,d-.135f),.06f);
            Box(Cream,new(0,h*.5f-.072f,0),new(w,.144f,d),.056f);
            for(int s=-1;s<=1;s+=2)
            for(int i=-1;i<=1;i+=2)
            {
                float x=i*w*.234f;
                Box(paint,new(x,0,s*(d*.5f-.063f)),new(w*.457f,h-.34f,.113f),.04f);
                Box(paint==Teal?Mint:paint==Red?Coral:Biscuit,new(x,0,s*(d*.5f-.014f)),
                    new(w*.388f,h-.444f,.048f));
                float y=(h-.65f)*.32f;
                Tube(Honey,.033f,new Vector3(x-.148f,y,s*d*.5f),new Vector3(x-.14f,y,s*(d*.5f+.069f)),
                    new Vector3(x+.14f,y,s*(d*.5f+.069f)),new Vector3(x+.148f,y,s*d*.5f));
                Box(paint,new(s*(w*.5f-.054f),0,i*d*.223f),new(.066f,h-.367f,d*.431f));
            }
            if (paint==Red)
            {
                // Four inset burners and an oven door on the aisle side.
                for(int s=-1;s<=1;s+=2)
                for(int i=-1;i<=1;i+=2)
                {
                    var p=new Vector3(s*.489f,h*.5f,i*.772f);
                    Turn(Smoke,p,(.392f,0),(.383f,.026f),(0,.026f));
                    Turn(Slate,p,(.319f,.026f),(.31f,.042f),(.29f,.042f),(.28f,.026f));
                    Turn(Ink,p,(.222f,.026f),(.193f,.049f),(0,.049f));
                }
                Box(Navy,new(-1.074f,-.012f,0),new(.122f,1.416f,2.836f),.055f);
                Box(Smoke,new(-1.137f,-.158f,0),new(.083f,.834f,2.495f));
                Box(Steel,new(-1.137f,.512f,0),new(.079f,.293f,2.708f));
                Tube(Honey,.045f,new Vector3(-1.2f,.283f,-1.106f),new Vector3(-1.2f,.283f,1.106f));
                for(int i=-2;i<=2;i++)
                    Ball(i==0?Red:Navy,new(-1.193f,.52f,i*.49f),new(.071f,.108f,.108f));
            }
            Fixture(name,size);
        }

        private void Panel(string name,Vector3 size,int color)
        {
            Box(color,Vector3.zero,size,.034f);
            Box(Honey,new(0,-size.y*.31f,0),new(size.x+.01f,.042f,size.z+.01f),.012f);
            Fixture(name,size);
        }

        private void Worktop(string name,Vector3 size)
        {
            float h=size.y;
            Box(Teal,new(0,-.04f,0),new(size.x-.04f,h-.08f,size.z-.04f),.04f);
            Box(Honey,new(0,h*.5f-.115f,0),new(size.x-.022f,.041f,size.z-.022f),.015f);
            Box(Cream,new(0,h*.5f-.05f,0),new(size.x,.1f,size.z),.046f);
            Fixture(name,size);
        }

        private void Tableware()
        {
            Turn(Red,Vector3.zero,(0,-.55f),(.37f,-.55f),(.463f,-.463f),(.5f,.871f),(.48f,.91f),(.433f,.91f),
                (.416f,.87f),(.39f,-.364f),(0,-.364f));
            Turn(Cream,Vector3.zero,(.501f,.86f),(.5f,.897f),(.46f,.92f),(.43f,.893f),(.428f,.796f));
            Turn(Cocoa,Vector3.zero,(.43f,.825f),(0,.825f));
            var handle=new Vector3[16];
            for(int i=0;i<16;i++)
                handle[i]=new(.439f+.37f*Sin(PI*i/15),.205f+.482f*Cos(PI*i/15),0);
            Tube(Red,.073f,handle);
            for(int i=0;i<10;i++)
                Ball(Cream,Radial(Tau*i/10)*.483f+Vector3.up*.21f,new(.066f,.095f,.066f),12);
            Finish("Huge_Mug");

            Turn(Teal,Vector3.zero,(0,-.44f),(.263f,-.44f),(.416f,.09f),(.5f,.64f),(.47f,.65f),(.35f,.03f),(0,-.26f));
            Turn(Gold,Vector3.zero,(.494f,.57f),(.505f,.662f),(.464f,.662f),(.466f,.595f));
            for(int i=0;i<6;i++)
            {
                var p=i==5?Vector3.up*1.24f:Radial(Tau*i/5)*.267f+Vector3.up*.635f;
                Ball(i%3==0?Lime:i%3==1?Red:Honey,p,new(.173f,.54f,.173f),20);
                Tube(Walnut,.018f,p+Vector3.up*.482f,p+new Vector3(.042f,.71f,0));
                Ball(Leaf,p+new Vector3(-.027f,.605f,0),new(.091f,.062f,.043f),12,-32);
            }
            Finish("Fruit_Bowl");
        }
    }
}
