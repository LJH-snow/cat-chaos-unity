using UnityEngine;
using UnityEngine.Rendering;

namespace CatChaos
{
    /// <summary>Static geometry only. The game places its movable toys on the empty surfaces.</summary>
    public static class Apartment
    {
        const string White = "FFF2D8", Cream = "FFDFB2", Maple = "DA9153", Oak = "A36140",
            Walnut = "694033", Brass = "ECA843", Red = "E76444", Mint = "79B8A5",
            Sea = "38888B", Ink = "354C58";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Transform Group(Transform t, string name, float x=0, float y=0, float z=0) =>
            Art.Node(t, name, V(x,y,z));
        static Transform Box(Transform t, float x,float y,float z,float w,float h,float d,string color) =>
            Art.Box(t,"Panel",V(x,y,z),V(w,h,d),color);
        static Transform Round(Transform t, float x,float y,float z,float w,float h,float d,string color,float r=.045f) =>
            Art.Round(t,"Trim",V(x,y,z),V(w,h,d),color,r);
        static Transform Ball(Transform t, float x,float y,float z,float w,float h,float d,string color) =>
            Art.Ball(t,"Detail",V(x,y,z),V(w,h,d),color);
        static Transform Drum(Transform t, float x,float y,float z,float w,float h,float d,string color) =>
            Art.Cylinder(t,"Drum",V(x,y,z),V(w,h,d),color);
        static void Solid(Transform t,float x,float y,float z,float w,float h,float d) =>
            Art.Solid(t,V(x,y,z),V(w,h,d));
        static void NoShadow(Transform t)
        {
            foreach (var renderer in t.GetComponentsInChildren<Renderer>())
                renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        public static void Build(Transform parent)
        {
            Transform home = Group(parent,"Sunroom");
            // Each wall has its own draw batch for the orbit camera. Physics is independent.
            Transform front = Group(parent,"WallFront"), back = Group(parent,"WallBack");
            Transform left = Group(parent,"WallLeft"), right = Group(parent,"WallRight");
            Floor(home);
            Shell(home,front,back,left,right);
            Entry(front);
            BayWindow(back);
            Rug(home);
            LivingRoom(home);
            Cabinet(home);
            Bookshelf(home);
            Kitchen(home,back);
            DiningRoom(home);
            Details(home,back,left,right);
        }

        static void Floor(Transform t)
        {
            Transform floor = Group(t,"Honey oak");
            Solid(floor,0,-.12f,0,13.6f,.24f,12);
            Box(floor,0,-.13f,0,58,.2f,58,"AB724A");
            string[] oak = { "E6A769", "E9AD70", "E6A264", "E19F63", "E8AA6D", "EDB174" };
            var rng = new System.Random(831);
            var grain = new System.Random(874);
            const float width = 12f/26;
            for(int j=0;j<26;j++)
            {
                float z=-6+(j+.5f)*width;
                for(float start=-6.8f;start<6.799f;)
                {
                    float end = Mathf.Min(6.8f, start + (start == -6.8f ? .78f+(j*1.23f)%2.42f : 3.37f));
                    if(6.8f-end<.32f) end=6.8f;
                    int plank=rng.Next(oak.Length);
                    Box(floor,(start+end)/2,-.03f,z,end-start-.011f,.06f,width-.008f,oak[plank]);
                    if(end-start>1.2f)
                    {
                        // Broken pairs of subdued strokes, short enough to stay within the plank.
                        float gx=Mathf.Lerp(start+.61f,end-.61f,(float)grain.NextDouble());
                        float gz=z+((float)grain.NextDouble()-.5f)*.28f;
                        float length=.34f+(float)grain.NextDouble()*.72f;
                        string tint=plank%2==0 ? "D89860" : "F0B579";
                        Box(floor,gx,.0006f,gz,length,.0015f,.016f,tint);
                        Box(floor,gx+.12f,.0006f,gz+.042f,length*.44f,.0015f,.011f,tint);
                    }
                    start=end;
                }
                Box(floor,-17.9f,-.044f,z,22.2f,.06f,width-.008f,oak[(j*5)%6]);
                Box(floor, 17.9f,-.044f,z,22.2f,.06f,width-.008f,oak[(j*5+3)%6]);
            }
            // Continue the boards outside the play area when one or two walls are cut away.
            for(int j=0;j<49;j++)
            {
                float z=6+(j+.5f)*width;
                Box(floor,0,-.044f, z,58,.06f,width-.008f,oak[(j*5+1)%6]);
                Box(floor,0,-.044f,-z,58,.06f,width-.008f,oak[(j*5+4)%6]);
            }
            NoShadow(floor);
        }

        static void Shell(Transform t,Transform front,Transform back,Transform left,Transform right)
        {
            Transform boundary = Group(t,"Room boundary");
            // Keep powered jumps and airborne objects inside the cutaway room.
            Solid(boundary,0,6,6.12f,14,12,.24f);
            Solid(boundary,0,6,-6.12f,14,12,.24f);
            foreach(int sign in new[]{-1,1})
            {
                var walls=sign<0?left:right;
                Solid(boundary,sign*6.92f,6,0,.24f,12,12.3f);
                Box(walls,sign*6.92f,2.7f,0,.24f,5.4f,12.2f,"FFDFB4");
                Box(walls,sign*6.775f,.54f,0,.05f,1.08f,12,"E8B481");
                for (int i=0;i<=15;i++)
                    Box(walls,sign*6.745f,.56f,-6+i*.8f,.045f,.87f,.055f,"F9CB98");
                Box(walls,sign*6.73f,1.05f,0,.15f,.115f,12,Cream);
                Box(walls,sign*6.74f,.095f,0,.14f,.19f,12,Oak);
                Box(walls,sign*6.73f,5.26f,0,.15f,.15f,12,White);
                NoShadow(walls);
            }
            Box(front,0,2.7f,-6.12f,13.6f,5.4f,.24f,"FFE4BC");
            Box(front,0,5.26f,-5.94f,13.6f,.15f,.15f,White);
            foreach(int s in new[]{-1,1})
            {
                float x=s<0?-3.07f:4.57f, length=s<0?7.46f:4.46f;
                Box(front,x,.54f,-5.978f,length,1.08f,.052f,"E8B481");
                Box(front,x,1.05f,-5.94f,length,.115f,.15f,Cream);
                Box(front,x,.095f,-5.94f,length,.19f,.14f,Oak);
                for(float a=.3f;a<length-.1f;a+=.8f)
                    Box(front,x-length*.5f+a,.56f,-5.939f,.055f,.87f,.045f,"F9CB98");
            }
            NoShadow(front);
            Box(back,0,.59f,6.12f,13.6f,1.18f,.24f,"F7C390");
            Box(back,0,.1f,5.94f,13.6f,.2f,.125f,Oak);
            Box(back,-4.91f,3.29f,6.12f,3.78f,4.22f,.24f,"FFE2B9");
            Box(back,4.29f,3.29f,6.12f,5.02f,4.22f,.24f,"FFE2B9");
            Box(back,-.62f,5.11f,6.12f,4.8f,.58f,.24f,"FFE2B9");
            Box(back,0,5.26f,5.94f,13.6f,.15f,.15f,White);
            NoShadow(back);
        }

        static void Entry(Transform front)
        {
            var door=Group(front,"Front door",1.5f,0,-6);
            Box(door,0,1.36f,.04f,1.57f,2.72f,.086f,"47333B");
            for(int i=-1;i<=1;i+=2)
            {
                Round(door,i*.788f,1.38f,.091f,.135f,2.76f,.184f,Maple);
                Round(door,i*.856f,1.404f,.064f,.056f,2.808f,.146f,Oak);
            }
            Round(door,0,2.777f,.106f,1.775f,.138f,.197f,Maple);
            Round(door,0,2.863f,.121f,1.887f,.061f,.243f,Oak);
            int fixedParts = door.childCount;
            Round(door,0,1.358f,.084f,1.425f,2.684f,.087f,"43847F",.028f);
            foreach(int s in new[]{-1,1})
            {
                Round(door,0,1.363f+s*.659f,.145f,1.197f,1.093f,.054f,"366F6C",.025f);
                Round(door,0,1.363f+s*.659f,.169f,1.115f,1.004f,.051f,"66A697",.025f);
                Drum(door,.707f,1.35f+s*.899f,.161f,.042f,.154f,.042f,Brass);
            }
            Round(door,-.563f,1.279f,.21f,.141f,.315f,.054f,Walnut,.022f);
            Face(door,-.563f,1.329f,.256f,.124f,Brass);
            Round(door,-.453f,1.329f,.303f,.286f,.067f,.081f,"FFCA68",.033f);
            Face(door,-.563f,1.206f,.243f,.048f,Brass);
            // A little enamel paw sign hangs from the upper panel.
            Face(door,0,2.379f,.226f,.072f,Brass);
            for(int i=-1;i<=1;i+=2)
                Rod(door,V(.239f*i,2.051f,.232f),V(0,2.379f,.232f),.017f,Cream);
            Face(door,0,1.951f,.235f,.603f,Walnut);
            Face(door,0,1.951f,.259f,.543f,"FFD883");
            Ball(door,0,1.889f,.295f,.266f,.196f,.044f,Oak);
            for(int i=0;i<4;i++)
                Ball(door,(i-1.5f)*.106f,i==0||i==3?1.986f:2.067f,.295f,.084f,.111f,.044f,Oak);

            // Keep the leaf, handle and hanging sign in their own moving batch.
            var hinge=Group(front.parent,"Door hinge",2.207f,0,-5.839f);
            while (door.childCount > fixedParts) door.GetChild(fixedParts).SetParent(hinge,true);
            NoShadow(hinge);

            var rack=Group(front,"Hall hooks",4.57f,2.753f,-5.929f);
            Round(rack,0,0,0,2.636f,.28f,.112f,Maple);
            for(int i=-2;i<=2;i++)
            {
                Rod(rack,V(i*.53f,0,.025f),V(i*.53f,.065f,.225f),.062f,Oak);
                Ball(rack,i*.53f,.064f,.212f,.12f,.12f,.12f,Brass);
            }
            var bag=Group(rack,"Canvas bag",-.531f,0,.186f);
            for(int i=-1;i<=1;i+=2)
                Rod(bag,Vector3.zero,V(i*.278f,-.362f,0),.071f,Red);
            Round(bag,0,-.732f,0,.786f,.836f,.242f,White,.12f);
            Round(bag,0,-.857f,.118f,.477f,.339f,.07f,Red,.032f);
            Face(bag,0,-.814f,.154f,.052f,Cream);
            var hat=Group(rack,"Straw hat",.713f,-.26f,.282f);
            hat.localRotation=Quaternion.Euler(-7,0,-14);
            Face(hat,0,0,0,1.044f,Maple);
            Face(hat,0,0,.026f,.981f,"FFCE79");
            Face(hat,0,0,.058f,.652f,Red);
            Ball(hat,0,0,.086f,.576f,.576f,.384f,"F8B356");
            var gallery=Group(front,"Bed print",-5.46f,2.62f,-5.889f);
            gallery.localRotation=Quaternion.Euler(0,180,0);
            PetPrint(gallery,0,true);
            // A string of festoon lights above the television.
            var garland=Group(front,"Fairy lights",-2.326f,3.631f,-5.864f);
            var prev=V(-1.838f,0,0);
            for(int i=0;i<=12;i++)
            {
                float f=i/12f;
                var pt=V((f-.5f)*3.676f,-.411f*Mathf.Sin(f*Mathf.PI),0);
                if(i>0) Rod(garland,prev,pt,.017f,Oak);
                Drum(garland,pt.x,pt.y-.036f,0,.064f,.081f,.064f,Walnut);
                Ball(garland,pt.x,pt.y-.112f,0,.126f,.148f,.126f,i%3==0?"FFAE73":i%3==1?"FFF3BA":"FFE385");
                prev=pt;
            }
            NoShadow(front);
        }

        static void BayWindow(Transform room)
        {
            var t = Group(room,"South-facing window",-.62f,0,6);
            Box(t,0,1.22f,-.12f,5.12f,.145f,.55f,White);
            Box(t,0,4.82f,0,5.04f,.16f,.23f,White);
            for(int i=-1;i<=1;i+=2)
            {
                Box(t,i*2.38f,3,0,.17f,3.7f,.23f,White);
                Box(t,i*1.05f,3.03f,.015f,.083f,3.61f,.13f,White);
            }
            Box(t,0,3.93f,0,4.8f,.08f,.16f,White);
            Drum(t,0,4.985f,-.29f,.068f,5.6f,.068f,Walnut).localRotation=Quaternion.Euler(0,0,90);
            foreach(int s in new[]{-1,1})
            {
                Ball(t,2.86f*s,4.985f,-.29f,.17f,.17f,.17f,Brass);
                for(int j=0;j<5;j++)
                {
                    float x = (1.96f+j*.159f)*s;
                    Ball(t,x,4.966f,-.29f,.062f,.21f,.08f,Brass);
                    Round(t,x,3.145f+j*.012f,-.27f-(j%2)*.08f,.24f,3.635f,.17f,j%2==0?"FBB748":"DB8632",.079f)
                        .localRotation=Quaternion.Euler(0,0,s*(j-4)*.98f);
                }
                Round(t,2.376f*s,2.48f,-.438f,.807f,.122f,.066f,"FFDC86");
            }

            // Extend below floor level so even the downward-looking camera sees treetops.
            var view = Group(room,"Little hillside town");
            Box(view,0,2,23,72,42,.25f,"83D8FE");
            Box(view,0,1.59f,22.79f,72,5.58f,.12f,"A1E2FC");
            Box(view,0,.71f,22.66f,72,3.77f,.12f,"C3EEF9");
            for(int i=-3;i<=3;i++)
            {
                float x=i*5.9f;
                Ball(view,x,-4.12f,18,11.8f,11.5f+(i%2)*1.6f,4,"77BBB6");
                Ball(view,x+2.2f,-4.32f,16,9,10.4f,3,"95CEA3");
                float y=3.33f+.896f*Mathf.Sin(i*2.34f);
                Ball(view,x+.45f,y,19,3.61f,.64f,1,"F8FCFF");
                Ball(view,x,y+.32f,19,1.49f,1.46f,1,"F8FCFF");
                Ball(view,x+.958f,y+.211f,19,1.197f,.956f,1,"F8FCFF");
                if((i&1)==1)
                    Ball(view,x+2.767f,y+.715f,18.85f,1.513f,.198f,.385f,"F8FCFF");
            }
            for(int i=-4;i<=4;i++)
            {
                float x=i*3.1f+.28f, y=Mathf.Sin(i*3.7f)*.65f+1.16f;
                Box(view,x,y-3,13,2.4f,6,2.6f,i%2==0?"F8CC91":"FFE5BF");
                Box(view,x,y,13,2.65f,.37f,2.75f,i%2==0?"CF664C":Sea);
                Box(view,x+.661f,y+.355f,13,.413f,.655f,.46f,White);
                Box(view,x+.661f,y+.71f,13,.471f,.117f,.535f,Red);
                foreach(int s in new[]{-1,1})
                    Box(view,x+s*.57f,y-1,11.68f,.54f,.94f,.14f,"617E83");
                Ball(view,x-1.3f,y-1.129f,10,2.52f,3.51f,2.43f,"5CA778");
                Ball(view,x-.96f,y-.384f,10,1.83f,2.19f,1.71f,"9DCC65");
                Ball(view,x+.33f,y-1.78f,8.1f,3.61f,3.47f,2.9f,"83B54C");
            }
            // Close foreground shrubs hide the cutaway floor when looking down through the glass.
            for(int j=-3;j<=3;j++)
                Ball(view,j*1.298f,.082f,7.006f,1.812f,1.793f+.157f*(j%3),1.525f,j%2==0?"83B54C":"9DCC65");
            NoShadow(view);
        }

        // Flat rounded panels keep the rug's corners curved without adding a physical step.
        static void Weave(Transform t,float w,float d,float r,float y,string color)
        {
            const int n=8;
            var points = new Vector3[4*n+1];
            var triangles = new int[4*n*3];
            for(int i=0;i<4*n;i++)
            {
                int q = i/n;
                float a = (q+(i%n)/(n-1f))*Mathf.PI*.5f;
                points[i+1]=V((q<2?1:-1)*(w/2-r)+Mathf.Sin(a)*r,0,
                    (q==0||q==3?1:-1)*(d/2-r)+Mathf.Cos(a)*r);
                triangles[i*3+1]=i+1;
                triangles[i*3+2]=(i+1)%(4*n)+1;
            }
            var mesh = new Mesh { name="Woven border",vertices=points,triangles=triangles };
            mesh.RecalculateNormals();
            var panel = Group(t,"Border",0,y,0);
            panel.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            panel.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Mat(color);
        }

        static void Rug(Transform room)
        {
            var t=Group(room,"Embroidered rug",-1.36f,0,-.06f);
            Weave(t,5.47f,4.51f,.45f,.005f,"BA4D3A");
            Weave(t,5.38f,4.42f,.42f,.008f,"E87955");
            Weave(t,5.1f,4.14f,.36f,.011f,"FFD89E");
            Weave(t,5.0f,4.04f,.32f,.014f,"D85A41");
            Weave(t,4.88f,3.92f,.29f,.017f,"EF855A");
            foreach(int s in new[]{-1,1})
            {
                for(int i=-10;i<=10;i++)
                    Box(t,.214f*i,.004f,s*2.297f,.102f,.007f,.167f,"FFDAAB");
                for(int j=-2;j<=2;j++)
                {
                    var tile=Group(t,"Lozenge",j*1.01f,.021f,1.55f*s);
                    tile.localRotation=Quaternion.Euler(0,45,0);
                    Box(tile,0,0,0,.327f,.005f,.327f,"FDD08D");
                    Box(tile,0,.004f,0,.203f,.005f,.203f,Red);
                    if (j<2) Box(t,(j+.5f)*1.01f,.021f,1.55f*s,.206f,.005f,.054f,"FDD08D");
                }
                for(int j=-1;j<=1;j++)
                    Box(t,2.11f*s,.021f,j*.771f,.115f,.005f,.115f,"FFD498").localRotation=Quaternion.Euler(0,45,0);
            }
            NoShadow(t);
        }

        static void Rod(Transform t, Vector3 low, Vector3 high, float width, string color)
        {
            Vector3 axis = high-low;
            Art.Cylinder(t,"Post",(low+high)*.5f,V(width,axis.magnitude,width),color)
                .localRotation=Quaternion.FromToRotation(Vector3.up,axis);
        }

        static void Table(Transform room, string name, float x,float z,float w,float h,float d, string color)
        {
            var t = Group(room,name,x,0,z);
            Round(t,0,h-.075f,0,w,.15f,d,color,.07f);
            Round(t,0,h-.194f,0,w-.38f,.091f,d-.38f,Oak);
            // A single volume keeps small toys out of unreachable gaps between legs.
            Solid(t,0,h*.5f,0,w,h,d);
            foreach (int i in new[]{-1,1})
            foreach (int j in new[]{-1,1})
            {
                float lx=i*(w*.5f-.246f), lz=j*(d*.5f-.246f);
                Rod(t,V(lx,0,lz),V(lx-i*.123f,h-.19f,lz-j*.123f),.137f,Oak);
                Drum(t,lx,.042f,lz,.144f,.08f,.144f,Walnut);
            }
        }

        static void LivingRoom(Transform room)
        {
            Table(room,"Coffee table",-.9f,.05f,2.9f,.76f,1.45f,"FFC783");

            var t = Group(room,"Lagoon sofa",-5.47f,0,.8f);
            foreach (int s in new[]{-1,1})
            {
                Round(t,0,.603f,s*1.979f,2.02f,1.021f,.36f,"398788",.16f);
                Solid(t,0,.603f,s*1.979f,2.02f,1.021f,.36f);
                foreach(int k in new[]{-1,1})
                    Drum(t,k*.75f,.105f,s*1.84f,.197f,.21f,.197f,Walnut);
            }
            Round(t,0,.337f,0,1.976f,.365f,4.07f,"286D73",.131f);
            Round(t,-.856f,.894f,0,.41f,1.499f,4.02f,"327F81",.148f);
            Solid(t,-.756f,.921f,0,.58f,1.44f,4.02f);
            Solid(t,.063f,.423f,0,1.936f,.654f,3.62f);

            for(int i=-1;i<=1;i++)
            {
                float z=i*1.194f;
                Round(t,.159f,.594f,z,1.741f,.312f,1.186f,"5FBAB2",.124f);
                Round(t,.198f,.59f,z,1.675f,.029f,1.105f,"93D8BE",.014f);
                var back = Group(t,"Tufted cushion",-.567f,1.165f,z);
                back.localRotation=Quaternion.Euler(0,0,9);
                Round(back,0,0,0,.437f,1.052f,1.178f,"4FA5A4",.182f);
                for(int k=-1;k<=1;k+=2)
                    Ball(back,.214f,.019f,k*.241f,.035f,.08f,.08f,"2B7A7C");
            }
            Pillow(t,-.016f,1.138f,-1.307f,-13,Brass,"FFDB87");
            Pillow(t,-.018f,1.155f,1.296f,15,"FFCF94",White);
            Pillow(t,.213f,1.043f,.67f,-17,Red,"FF9A74");
        }

        static void Pillow(Transform t,float x,float y,float z,float tilt,string color,string thread)
        {
            var p=Group(t,"Throw pillow",x,y,z);
            p.localRotation=Quaternion.Euler(tilt,tilt*.7f,18);
            Round(p,0,0,0,.32f,.738f,.741f,color,.156f);
            Round(p,0,0,0,.055f,.758f,.758f,thread,.025f);
            Ball(p,.163f,0,0,.039f,.105f,.105f,thread);
        }

        static void Cabinet(Transform room)
        {
            var t = Group(room,"Sideboard",-.55f,0,5.32f);
            Solid(t,0,.525f,0,3.5f,1.05f,1);
            foreach(int i in new[]{-1,1})
            foreach(int j in new[]{-1,1})
                Rod(t,V(i*1.54f,0,j*.34f),V(i*1.477f,.24f,j*.315f),.121f,Oak);
            Round(t,0,.569f,0,3.374f,.8f,.907f,Oak);
            Round(t,0,.9875f,0,3.5f,.125f,1,"F3B671");
            for(int i=-1;i<=1;i++)
            {
                float x=i*1.096f;
                Round(t,x,.555f,-.455f,1.063f,.685f,.087f,i==0?"FAC27F":Maple,.039f);
                Round(t,x,.638f,-.522f,.31f,.064f,.086f,Walnut,.031f);
                if(i!=0)
                    for(int k=-3;k<=3;k++)
                        Box(t,x+k*.129f,.392f,-.501f,.019f,.24f,.012f,"B9754A");
            }
        }

        static void Bookshelf(Transform room)
        {
            var t = Group(room,"Reading nook",-4.75f,0,5.32f);
            Solid(t,0,.72f,0,3.35f,1.44f,1.02f);
            Round(t,0,1.38f,0,3.35f,.12f,1.02f,"F1B26C");
            Box(t,0,.71f,.42f,3.19f,1.35f,.111f,Walnut);
            Box(t,0,.088f,0,3.184f,.176f,.92f,Oak);
            Box(t,0,.748f,0,3.184f,.082f,.938f,Maple);
            for(int i=0;i<=3;i++)
                Round(t,1.049f*(i-1.5f),.722f,0,.086f,1.305f,.931f,Maple,.025f);
            string[] spines = { "ED7248", Sea, "F6C051", White, Mint, "CB4940", "FFDB9E", "4A636C" };
            for(int i=0;i<3;i++)
            for(int j=0;j<2;j++)
            {
                float x = 1.049f*(i-1), y=j==0?.176f:.79f;
                if((j==0&&i!=1)||(j==1&&i==1))
                {
                    var drawer = Group(t,"Linen bin",x,y,-.079f);
                    Round(drawer,0,.214f,0,.87f,.428f,.723f,j==0?"F6CB88":Mint);
                    Round(drawer,0,.404f,0,.9f,.07f,.75f,j==0?Maple:"529684",.03f);
                    Round(drawer,0,.233f,-.368f,.298f,.136f,.031f,White,.015f);
                    Box(drawer,0,.236f,-.388f,.205f,.025f,.01f,Oak);
                }
                else
                {
                    for(int k=0;k<7;k++)
                    {
                        int n = (i*7+j*3+k*5)%spines.Length;
                        float h=.301f+.061f*(n%4), bx=x+(k-3)*.13f;
                        float z=-.13f-.018f*(n%3);
                        Round(t,bx,y+h*.5f,z,.122f,h,.538f,spines[n],.012f);
                        Box(t,bx,y+h-.069f,z-.272f,.109f,.027f,.013f,n==3?Red:Cream);
                    }
                }
            }
        }

        static void Kitchen(Transform room,Transform back)
        {
            var t=Group(room,"Pistachio galley",4.15f,0,5.22f);
            Solid(t,0,.61f,0,5,1.22f,1.4f);
            Box(t,0,.108f,0,4.73f,.216f,1.081f,"50645D");
            Round(t,0,.645f,0,4.9f,.982f,1.19f,"497D72");
            Round(t,0,1.137f,0,5,.166f,1.4f,White,.059f);
            for(int i=0;i<4;i++)
            {
                float x=(i-1.5f)*1.201f;
                if(i==2)
                {
                    Round(t,x,.611f,-.602f,1.164f,.856f,.092f,"45636B");
                    Round(t,x,.528f,-.645f,.968f,.57f,.039f,"2A3D4B",.016f);
                    Round(t,x,.537f,-.668f,.768f,.375f,.018f,"46606D",.008f);
                    Round(t,x,.769f,-.722f,.91f,.067f,.128f,Cream,.026f);
                    for(int j=-1;j<=1;j++)
                        Drum(t,x+.316f*j,.943f,-.682f,.133f,.102f,.133f,White).localRotation=Quaternion.Euler(90,0,0);
                }
                else
                {
                    Round(t,x,.611f,-.605f,1.167f,.866f,.094f,"85C3A6");
                    Round(t,x,.547f,-.656f,.955f,.525f,.035f,"78B599",.017f);
                    Round(t,x,.908f,-.702f,.307f,.059f,.092f,Brass,.025f);
                }
            }
            // Tiled splashback with shallow grout lines.
            var wall=Group(back,"Galley wall",4.15f,0,5.22f);
            var tiles=Group(wall,"Tile",0,1.997f,.757f);
            Box(tiles,0,0,0,5,1.552f,.059f,"B8CEB9");
            for(int j=0;j<4;j++)
            for(int i=0;i<10;i++)
                Box(tiles,(i-4.5f)*.5f,(j-1.5f)*.386f,-.032f,.484f,.368f,.025f,
                    (i+j*3)%7==0?"DAEACC":"FFF6E1");
            Box(tiles,0,.796f,-.036f,5,.07f,.122f,Maple);
            NoShadow(tiles);

            var cupboards=Group(wall,"Wall cabinets",1.082f,4.229f,.503f);
            Solid(cupboards,0,0,0,2.695f,1.28f,.565f);
            Round(cupboards,0,0,0,2.633f,1.256f,.483f,"446F62");
            for(int j=-1;j<=1;j++)
            {
                Round(cupboards,j*.872f,0,-.272f,.847f,1.219f,.095f,"92C8A8");
                Round(cupboards,j*.872f,.065f,-.317f,.661f,.858f,.039f,"ABDABB",.018f);
                Ball(cupboards,j*.872f,-.475f,-.365f,.102f,.102f,.105f,Brass);
            }
            Round(cupboards,0,-.646f,-.024f,2.702f,.086f,.611f,Maple,.032f);
            Clock(wall,-1.325f,3.907f,.64f);

            var tools = Group(t,"Utensils",1.931f,1.22f,-.112f);
            Drum(tools,0,.224f,0,.409f,.448f,.409f,"E88145");
            Drum(tools,0,.42f,0,.44f,.071f,.44f,"FFC582");
            Drum(tools,0,.459f,0,.364f,.013f,.364f,Walnut);
            for(int i=-1;i<=1;i++)
            {
                var spoon = Group(tools,"Spoon",i*.11f,.392f,i*.061f);
                spoon.localRotation = Quaternion.Euler(i*13,0,i*-12);
                Rod(spoon,Vector3.zero,V(0,.462f,0),.045f,i==0?Ink:Oak);
                Ball(spoon,0,.493f,0,.138f,.227f,.069f,i==0?Ink:Maple);
            }
            Solid(tools,0,.36f,0,.46f,.72f,.46f);

            var fridge=Group(room,"Retro icebox",6.133f,0,2.87f);
            fridge.localRotation=Quaternion.Euler(0,90,0);
            Solid(fridge,0,1.379f,0,1.486f,2.758f,1.168f);
            Round(fridge,0,1.395f,.102f,1.478f,2.719f,1.047f,"82B8AE",.16f);
            Round(fridge,0,.928f,-.438f,1.463f,1.75f,.303f,"ADDACB",.138f);
            Round(fridge,0,2.297f,-.438f,1.463f,.896f,.303f,"ADDACB",.138f);
            Round(fridge,-.496f,1.357f,-.65f,.089f,.583f,.136f,White);
            Round(fridge,-.496f,2.208f,-.65f,.089f,.44f,.136f,White);
            var note=Group(fridge,"Shopping list",.157f,1.175f,-.599f);
            note.localRotation=Quaternion.Euler(0,0,11);
            Box(note,0,0,0,.425f,.502f,.018f,White);
            Ball(note,0,.208f,-.032f,.098f,.098f,.055f,Red);
            for(int i=0;i<3;i++) Box(note,-.024f,i*.091f-.112f,-.013f,.251f-i*.026f,.019f,.011f,Oak);
            Face(fridge,.316f,2.261f,-.599f,.243f,Brass);
            Face(fridge,.15f,2.386f,-.603f,.178f,Red);
        }

        static void Face(Transform t,float x,float y,float z,float diameter,string color)
        {
            Drum(t,x,y,z,diameter,.043f,diameter,color).localRotation=Quaternion.Euler(90,0,0);
        }

        static void Clock(Transform t,float x,float y,float z)
        {
            var c=Group(t,"Ten past ten",x,y,z);
            Face(c,0,0,0,1.354f,Oak);
            Face(c,0,0,-.037f,1.251f,White);
            for(int i=0;i<12;i++)
            {
                float angle = i*Mathf.PI/6;
                bool major = i%3==0;
                Box(c,.513f*Mathf.Sin(angle),.513f*Mathf.Cos(angle),-.064f,major?.055f:.026f,
                    major?.139f:.075f,.023f,major?Red:Maple).localRotation=Quaternion.Euler(0,0,-30*i);
            }
            Rod(c,V(0,0,-.094f),V(-.248f,.153f,-.094f),.064f,Ink);
            Rod(c,V(0,0,-.114f),V(.336f,.214f,-.114f),.048f,Ink);
            Face(c,0,0,-.135f,.113f,Red);
        }

        static void DiningRoom(Transform room)
        {
            Table(room,"Dining table",4.3f,.65f,2.6f,1.16f,1.8f,"F6B56B");
            foreach(int s in new[]{-1,1})
            {
                var t=Group(room,"Wishbone chair",4.3f,0,.65f+s*1.599f);
                t.localRotation=Quaternion.Euler(0,s>0?0:180,0);
                Solid(t,0,.337f,0,1.024f,.674f,.949f);
                Solid(t,0,1.011f,.413f,1.021f,.779f,.132f);
                foreach(int i in new[]{-1,1})
                {
                    foreach(int j in new[]{-1,1})
                        Rod(t,V(i*.409f,0,j*.388f),V(i*.319f,.61f,j*.313f),.102f,Oak);
                    Rod(t,V(i*.4f,.53f,.382f),V(i*.438f,1.355f,.46f),.091f,Oak);
                }
                Round(t,0,.545f,0,1.024f,.14f,.949f,Maple,.065f);
                Round(t,0,.632f,-.049f,.947f,.081f,.775f,"F6B244",.038f);
                Round(t,0,1.261f,.424f,1.035f,.304f,.158f,Maple,.079f);
            }
        }

        static void Details(Transform room,Transform back,Transform left,Transform right)
        {
            Poster(Group(back,"Sunset print",-4.857f,3.454f,5.898f));
            var prints=Group(left,"Gallery",-6.706f,3.243f,.728f);
            prints.localRotation=Quaternion.Euler(0,-90,0);
            PetPrint(prints,-.954f,false);
            PetPrint(prints,.954f,true);

            var shelf=Group(right,"Breakfast shelf",6.673f,2.811f,.705f);
            shelf.localRotation=Quaternion.Euler(0,90,0);
            Round(shelf,0,0,-.114f,2.04f,.118f,.479f,Maple);
            for(int i=-1;i<=1;i+=2)
                Rod(shelf,V(.793f*i,-.316f,.081f),V(.793f*i,-.037f,-.278f),.074f,Oak);
            for(int j=-1;j<=1;j++)
            {
                float h=.477f+j*.077f;
                Drum(shelf,j*.469f,.06f+h/2,-.126f,.356f,h,.356f,j==0?Mint:j<0?Red:Brass);
                Drum(shelf,j*.469f,.09f+h,-.126f,.374f,.08f,.374f,White);
                Face(shelf,j*.469f,.06f+h/2,-.301f,.149f,Cream);
            }
            var fish=Group(right,"Fish print",6.706f,3.365f,-1.484f);
            fish.localRotation=Quaternion.Euler(0,90,0);
            PetPrint(fish,0,false);

            Plant(room,-5.84f,3.851f);
            Lamp(room,-5.796f,-2.213f);
        }

        // The prints face local -Z. Overlapping flat pieces imitate a layered paper cutout.
        static void Poster(Transform t)
        {
            Round(t,0,0,0,2.426f,2.108f,.139f,Oak);
            Box(t,0,0,-.071f,2.302f,1.997f,.026f,White);
            Box(t,0,0,-.091f,2.083f,1.795f,.021f,"FFC97A");
            Face(t,.425f,.313f,-.134f,.727f,"FFF1BB");
            for(int i=0;i<3;i++)
                Round(t,-.461f+i*.125f,.48f-i*.11f,-.121f,.507f+i*.113f,.032f,.023f,White,.011f);
            Box(t,0,-.404f,-.163f,2.083f,.978f,.032f,Red);
            Box(t,0,-.52f,-.181f,2.083f,.745f,.034f,"BC5560");
            for(int i=0;i<4;i++)
                Box(t,.506f-(i%2)*.132f,-.009f-i*.154f,-.204f,.576f-i*.096f,.031f,.018f,Cream);

            // A silhouette of a cat watching the sea.
            Box(t,0,-.809f,-.224f,2.083f,.172f,.041f,Ink);
            Ball(t,-.404f,-.381f,-.26f,.642f,.876f,.073f,Ink);
            Ball(t,-.404f,.098f,-.26f,.721f,.599f,.083f,Ink);
            for(int i=-1;i<=1;i+=2)
                Box(t,-.404f+i*.218f,.311f,-.256f,.21f,.25f,.064f,Ink)
                    .localRotation=Quaternion.Euler(0,0,i*-22);
            Rod(t,V(-.254f,-.641f,-.261f),V(.369f,-.64f,-.261f),.131f,Ink);
            Ball(t,.371f,-.64f,-.261f,.128f,.13f,.125f,Ink);
            NoShadow(t);
        }

        static void PetPrint(Transform wall,float x,bool paw)
        {
            var t=Group(wall,paw?"Paw":"Sardine",x,paw?.175f:-.15f,0);
            Round(t,0,0,0,1.557f,1.853f,.132f,Oak);
            Box(t,0,0,-.072f,1.436f,1.726f,.025f,White);
            Box(t,0,0,-.093f,1.263f,1.554f,.022f,paw?Sea:Red);
            if(paw)
            {
                Ball(t,0,-.201f,-.132f,.758f,.593f,.063f,Cream);
                foreach(int s in new[]{-1,1})
                {
                    Ball(t,s*.164f,.328f,-.134f,.24f,.336f,.061f,Cream);
                    Ball(t,s*.437f,.126f,-.134f,.211f,.316f,.061f,Cream)
                        .localRotation=Quaternion.Euler(0,0,-s*21);
                }
            }
            else
            {
                var fish=Group(t,"Goldfish",0,0,-.134f);
                fish.localRotation=Quaternion.Euler(0,0,32);
                Ball(fish,.097f,0,0,.923f,.539f,.072f,White);
                Box(fish,-.413f,0,0,.295f,.295f,.06f,White).localRotation=Quaternion.Euler(0,0,45);
                Face(fish,.32f,.051f,-.044f,.088f,Ink);
                Face(fish,.006f,.472f,0,.122f,Cream);
                Face(fish,-.254f,.63f,0,.088f,Cream);
            }
            NoShadow(t);
        }

        static void Plant(Transform room,float x,float z)
        {
            var t=Group(room,"Paradise palm",x,0,z);
            Solid(t,0,.414f,0,.701f,.828f,.701f);
            Drum(t,0,.405f,0,.756f,.761f,.756f,"C46342");
            Drum(t,0,.697f,0,.843f,.186f,.843f,"F49058");
            Drum(t,0,.415f,0,.771f,.112f,.771f,"F6BC79");
            Drum(t,0,.795f,0,.724f,.035f,.724f,Walnut);
            string[] colors={"4E904B","80B754","407D55","A2BF52"};
            for(int i=0;i<10;i++)
            {
                var leaf=Group(t,"Frond",0,.721f,0);
                leaf.localRotation=Quaternion.Euler(0,i*137.51f,0);
                float length=1.024f+i*.139f;
                float offset=.17f+(9-i)*.053f;
                Vector3 high=V(offset,length,0);
                Rod(leaf,Vector3.zero,high,.039f,"407D55");
                Vector3 center=high*.791f;
                var blade=Art.Ball(leaf,"Blade",center,V(.153f,.821f+i*.048f,.442f),colors[i%4]);
                blade.localRotation=Quaternion.Euler(24,0,-72f+i*6.38f);
            }
        }

        static void Lamp(Transform room,float x,float z)
        {
            var t=Group(room,"Reading lamp",x,0,z);
            Solid(t,0,1.606f,0,.311f,3.212f,.311f);
            Solid(t,0,.083f,0,.711f,.166f,.711f);
            Solid(t,0,2.923f,0,.897f,.579f,.901f);
            Drum(t,0,.067f,0,.777f,.134f,.777f,Oak);
            Drum(t,0,.136f,0,.537f,.097f,.537f,Brass);
            Drum(t,0,1.458f,0,.086f,2.653f,.086f,Walnut);
            Drum(t,0,2.573f,0,.161f,.217f,.161f,Brass);
            Ball(t,0,2.722f,0,.336f,.331f,.336f,"FFF3B0");
            Drum(t,.252f,2.493f,0,.013f,.424f,.013f,Oak);
            Ball(t,.252f,2.281f,0,.07f,.082f,.07f,Brass);
            for(int i=0;i<22;i++)
            {
                var pleat=Group(t,"Pleat",0,2.942f,0);
                pleat.localRotation=Quaternion.Euler(0,i*360f/22,0);
                Box(pleat,0,0,.453f,.166f,.669f,.029f,i%2==0?"FFD57A":"FFBE5B")
                    .localRotation=Quaternion.Euler(-17,0,0);
            }
            Drum(t,0,3.256f,0,.737f,.038f,.737f,Maple);
            Drum(t,0,2.627f,0,1.123f,.034f,1.123f,"FFEBA8");
        }
    }
}
