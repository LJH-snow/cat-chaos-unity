using System;
using System.Collections.Generic;
using UnityEngine;
using static CatChaos.Art;

namespace CatChaos
{
    // Model origins are at the bottom of each object. Every item, including each
    // individual book, is its own body so swiping one can start a chain reaction.
    public static class Props
    {
        const string Ivory = "FFF0C9", Ink = "352B40", Coral = "F65B4A", Gold = "FFB52B",
            Blue = "325DAB", Teal = "149C9E", Mint = "8CD7C5", Rose = "F98594";
        static readonly Dictionary<string, Mesh> Profiles = new();

        public static void Build(Transform parent, Action<Transform, Vector3, int, string, bool> register,
            Action<Transform> fish, Action<Transform> bed)
        {
            void Put(Action<Transform> model, Vector3 pos, Vector3 size, int value, string label,
                bool fragile = false, float angle = 0)
            {
                Transform item = Node(parent, label, pos + Vector3.up * .006f);
                item.localRotation = Quaternion.Euler(0, angle, 0);
                model(item);
                register(item, size, value, label, fragile);
            }

            void Cup(Vector3 p, string color, float angle) =>
                Put(t => Mug(t, color), p, new(.51f, .37f, .37f), 90, "马克杯", true, angle);
            void Pot(Vector3 p) => Put(Plant, p, new(.56f, .75f, .56f), 140, "多肉盆栽", true);
            void Jar(Vector3 p, string color) =>
                Put(t => Vase(t, color), p, new(.51f, .84f, .51f), 180, "金边花瓶", true);
            void Fruit(Vector3 p, string color) =>
                Put(t => Apple(t, color), p, new(.32f, .34f, .32f), 40, "苹果");
            void Dish(Vector3 p) => Put(Plate, p, new(.67f, .094f, .67f), 80, "瓷盘", true);
            void Toy(Vector3 p, float yaw) => Put(Duck, p, new(.42f, .45f, .5f), 60, "小黄鸭", false, yaw);
            void Yarn(Vector3 p, string color) =>
                Put(t => Wool(t, color), p, new(.48f, .48f, .48f), 50, "毛线球");
            void Book(Vector3 p, string color, float yaw) =>
                Put(t => Novel(t, color), p, new(.69f, .136f, .44f), 50, "漫画书", false, yaw);

            // Coffee table. Keep the front right edge just within paw reach.
            const float coffee = .76f;
            Jar(new(-1.9f, coffee, .34f), Teal);
            Toy(new(-1.98f, coffee, -.337f), -24);
            Fruit(new(-1.32f, coffee, -.405f), "9ACD45");
            Fruit(new(-.62f, coffee, -.33f), "ED403C");
            Book(new(-.94f, coffee, .286f), Coral, -7);
            Book(new(-.94f, coffee + .139f, .286f), Blue, 10);
            Cup(new(.177f, coffee, -.354f), Coral, -9);
            Pot(new(.138f, coffee, .398f));

            // Window seat.
            const float sill = 1.05f;
            Pot(new(-1.87f, sill, 5.26f));
            Put(Radio, new(-.88f, sill, 5.365f), new(.96f,.64f,.42f), 220, "复古收音机", false, -8);
            Put(Picture, new(.11f, sill, 5.35f), new(.67f, .67f, .32f), 120, "落日相框", true, 8);
            Jar(new(.874f, sill, 5.23f), Coral);

            // Kitchen and the prize fish.
            const float counter = 1.22f;
            Cup(new(2.243f, counter, 4.89f), Teal, -18);
            Put(Milk, new(2.768f, counter, 5.35f), new(.39f,.72f,.39f), 80, "鲜奶", false, -9);
            Fruit(new(2.982f, counter, 4.808f), "EE443A");
            Dish(new(3.867f, counter, 5.017f));
            fish(Fish(parent, new(3.867f, 1.385f, 5.017f)));
            Jar(new(4.897f, counter, 5.448f), Blue);
            Cup(new(5.34f, counter, 4.866f), Gold, 14);
            Fruit(new(4.665f, counter, 4.794f), "95C442");

            const float table = 1.16f;
            Dish(new(3.54f, table, .28f));
            Dish(new(5.07f, table, .29f));
            Fruit(new(4.31f, table, .075f), "E63B38");
            Jar(new(4.268f, table, 1.242f), Blue);
            Cup(new(3.419f, table, 1.0f), Gold, -12);
            Put(Milk, new(5.333f, table, 1.179f), new(.39f,.72f,.39f), 80, "鲜奶", false, 8);
            Fruit(new(3.947f, table, .798f), "91C341");
            Toy(new(4.814f, table, 1.009f), 9);

            // Leave a gap between books: tall, narrow covers work like dominoes.
            string[] covers = { Teal, Coral, Gold, Blue, Rose, Teal, "8F6FBD", Gold, Coral, Blue };
            for (int i = 0; i < covers.Length; i++)
            {
                string color = covers[i];
                Put(t => Novel(t, color, true), new(-6.19f + .222f * i, 1.44f, 5.2f),
                    new(.136f, .69f, .44f), 50, "精装书");
            }
            Put(FortuneCat, new(-3.596f, 1.44f, 5.3f), new(.712f,.89f,.54f), 250, "招财猫", true);

            // Floor toys and delivery boxes.
            Yarn(new(1.295f, 0, -2.63f), "EC5479");
            Toy(new(-2.88f, 0, -1.597f), -28);
            Yarn(new(-2.77f, 0, 2.897f), Gold);
            Toy(new(.942f, 0, 3.157f), 37);
            Yarn(new(2.735f, 0, -4.416f), Teal);
            void Parcel(Vector3 p, float scale, float yaw)
            {
                Vector3 size = new Vector3(1.05f, .824f, .915f) * scale;
                Put(t => Carton(t, scale), p, size, 70, "快递箱", false, yaw);
            }
            Parcel(new(4.148f, 0, -3.647f), 1f, -6);
            Parcel(new(4.118f, .827f, -3.653f), .77f, 5);
            Parcel(new(5.331f, 0, -3.497f), .88f, 8);
            Parcel(new(3.573f, 0, -4.728f), .8f, -17);
            bed(Basket(parent));
        }

        // A cross section from the underside to the lip, swept about Y. The
        // same mesh is reused on subsequent items and rounds.
        static Transform Turn(Transform parent, string shape, string color,
            params (float r, float y)[] section)
        {
            const int n = 28;
            if (!Profiles.TryGetValue(shape, out Mesh mesh) || !mesh)
            {
                var vertices = new Vector3[n * section.Length];
                var faces = new List<int>((section.Length - 1) * n * 6);
                for (int row = 0; row < section.Length; row++)
                {
                    for (int side = 0; side < n; side++)
                    {
                        float angle = 2 * Mathf.PI * side / n;
                        int a = row * n + side;
                        int b = row * n + (side + 1) % n;
                        vertices[a] = new Vector3(Mathf.Cos(angle) * section[row].r,
                            section[row].y, Mathf.Sin(angle) * section[row].r);
                        if (row + 1 == section.Length) continue;
                        if (section[row].r > 0) { faces.Add(a); faces.Add(a + n); faces.Add(b); }
                        if (section[row + 1].r > 0) { faces.Add(b); faces.Add(a + n); faces.Add(b + n); }
                    }
                }
                mesh = new Mesh { name = shape, vertices = vertices };
                mesh.SetTriangles(faces, 0);
                mesh.RecalculateNormals();
                Profiles[shape] = mesh;
            }
            var part = Node(parent, shape, Vector3.zero);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat(color);
            return part;
        }

        static void Vase(Transform t, string color)
        {
            Turn(t, "Glaze", color, (0,0),(.145f,0),(.17f,.026f),(.243f,.22f),(.258f,.316f),
                (.237f,.423f),(.126f,.588f),(.094f,.68f),(.128f,.82f),(.098f,.828f),(.067f,.675f),(0,.61f));
            Turn(t, "Gilded lip", Gold, (.098f,.81f),(.136f,.806f),(.139f,.834f),(.132f,.844f),(.095f,.84f),(.092f,.813f));
            Turn(t, "Painted band", Ivory, (.25f,.25f),(.262f,.316f),(.255f,.35f));
            Turn(t, "Thin band", Gold, (.25f,.372f),(.246f,.395f));
            Cylinder(t, "Shadow", new(0,.718f,0), new(.163f,.008f,.163f), Ink);
        }

        static void Mug(Transform root, string color)
        {
            var t = Node(root, "Cup", new(.064f,0,0));
            Turn(t, "Enamel", color, (0,0),(.13f,0),(.169f,.028f),(.18f,.30f),(.184f,.35f),
                (.178f,.366f),(.154f,.366f),(.15f,.09f),(0,.08f));
            Cylinder(t, "Coffee", new(0,.31f,0), new(.31f,.018f,.31f),"713A2A");
            Turn(t, "Rim", Ivory, (.185f,.337f),(.188f,.359f),(.179f,.373f),(.154f,.373f),(.149f,.356f));
            var loop = Turn(t, "Handle", color, (.075f,-.02f),(.119f,-.021f),(.126f,0),(.116f,.025f),
                (.072f,.024f),(.067f,0),(.075f,-.02f));
            loop.localPosition = new(-.202f,.191f,0);
            loop.localRotation = Quaternion.Euler(90,0,0);
            Paw(t, new(0,.173f,-.177f), .65f, Ivory);
        }

        static void Paw(Transform t, Vector3 position, float scale, string color)
        {
            var paw = Node(t, "Paw print", position);
            paw.localScale = Vector3.one * scale;
            Ball(paw, "Pad", new(0,-.038f,0), new(.145f,.112f,.032f), color);
            for (int i=-1; i<=1; i++)
                Ball(paw, "Toe", new(i*.076f,.07f-Mathf.Abs(i)*.031f,0),
                    new(.057f,.072f,.038f), color).localEulerAngles = new(0,0,-i*22);
        }

        static void Plate(Transform t)
        {
            Turn(t, "Porcelain", Ivory, (0,0),(.193f,0),(.271f,.042f),(.335f,.072f),
                (.338f,.094f),(.319f,.094f),(.189f,.042f),(0,.042f));
            Turn(t, "Blue edge", Blue, (.328f,.086f),(.302f,.09f),(.296f,.083f));
        }

        static void Apple(Transform t, string color)
        {
            Ball(t, "Apple", new(0,.147f,0), new(.32f,.294f,.32f), color);
            Cylinder(t,"Stem",new(0,.304f,0),new(.028f,.075f,.028f),"633625").localEulerAngles = new(0,0,-13);
            Ball(t,"Leaf",new(-.064f,.323f,0),new(.154f,.042f,.079f),"368D46").localEulerAngles = new(0,0,-17);
            Ball(t,"Glint",new(-.064f,.214f,-.122f),new(.044f,.061f,.018f),"FFF1BA").localEulerAngles = new(25,25,-12);
        }

        static void Plant(Transform t)
        {
            Turn(t, "Earthenware", "E37347", (0,0),(.173f,0),(.226f,.325f),(.206f,.332f),(0,.3f));
            Cylinder(t,"Pot rim",new(0,.323f,0),new(.493f,.088f,.493f),"FC9459");
            Cylinder(t,"Compost",new(0,.365f,0),new(.42f,.021f,.42f),"63394A");
            Turn(t, "White wash", Ivory,(.179f,.022f),(.206f,.178f));
            for(int i=0; i<12; i++)
            {
                var pivot = Node(t, "Leaf base", new(0,.342f,0));
                pivot.localRotation = Quaternion.Euler(i < 7 ? 56 : 27, i*137.5f,0);
                Ball(pivot,"Succulent", new(0,.198f,0),new(.14f,.356f,.117f),
                    i < 7 ? "289877" : "89BD63");
            }
            Ball(t,"Bud",new(0,.576f,0),new(.125f,.359f,.118f),"C2D963");
        }

        static void Novel(Transform t, string color, bool upright = false)
        {
            var book = Node(t,"Binding",new(0,upright ? .345f : .068f,0));
            if (upright) book.localRotation = Quaternion.Euler(0,0,90);
            Box(book,"Pages",Vector3.zero,new(.666f,.1f,.41f),Ivory);
            for(int i=-1; i<=1; i+=2)
            {
                Round(book,"Cover",new(0,.058f*i,0),new(.69f,.02f,.44f),color,.009f);
                Box(book,"Gold stamp",new(i*.267f,0,-.221f),new(.028f,.114f,.01f),Gold);
            }
            Round(book,"Spine",new(0,0,-.195f),new(.69f,.13f,.05f),color,.018f);
            Box(book,"Title",new(0,0,-.221f),new(.253f,.065f,.009f),Ivory);
            Box(book,"Bookplate",new(0,.069f,.03f),new(.325f,.008f,.193f),Ivory);
        }

        static void Duck(Transform t)
        {
            Ball(t,"Duck",new(0,.137f,.05f),new(.42f,.275f,.435f),Gold);
            Ball(t,"Head",new(0,.308f,-.074f),new(.318f,.298f,.316f),"FFD538");
            Ball(t,"Beak",new(0,.268f,-.221f),new(.194f,.073f,.115f),"FF7023");
            for (int i=-1; i<=1; i+=2)
            {
                Ball(t,"Wing",new(.171f*i,.151f,.066f),new(.099f,.157f,.229f),"FFDE4B");
                Ball(t,"Eye",new(.081f*i,.336f,-.206f),new(.046f,.055f,.033f),Ink);
            }
        }

        static void Wool(Transform t, string color)
        {
            Ball(t,"Wool",new(0,.24f,0),Vector3.one*.476f,color);
            for(int i=0; i<5; i++)
            {
                var thread = Turn(t,"Yarn",i%2==0 ? Ivory : "FFBC67",
                    (.227f,-.014f),(.242f,-.013f),(.245f,0),(.242f,.014f),(.227f,.014f));
                thread.localPosition = new(0,.24f,0);
                thread.localRotation = Quaternion.Euler(23+i*26, 74*i, 28+i*14);
            }
        }

        // Rotate a cylinder to put its circular face toward the camera.
        static void Disk(Transform t, Vector3 center, float diameter, float depth, string color)
        {
            Cylinder(t, "Dial", center, new(diameter, depth, diameter), color).localEulerAngles = new(90,0,0);
        }

        static void Radio(Transform t)
        {
            Round(t, "Cabinet", new(0,.273f,0), new(.96f,.546f,.416f), Teal, .094f);
            Round(t, "Bakelite", new(0,.268f,-.202f), new(.876f,.461f,.046f), Mint, .022f);
            Disk(t, new(-.19f,.271f,-.232f), .393f,.035f, Ivory);
            Disk(t, new(-.19f,.271f,-.253f), .323f,.022f, Ink);
            for(int i=-2; i<=2; i++)
                Round(t,"Grille",new(-.19f,.272f+.053f*i,-.267f),new(.319f-i*i*.018f,.017f,.025f),Mint,.008f);
            Round(t,"Tuner",new(.207f,.352f,-.232f),new(.335f,.134f,.025f),Ivory,.011f);
            Box(t,"Needle",new(.155f,.352f,-.248f),new(.017f,.107f,.01f),Coral);
            for(int i=-1; i<=1; i+=2)
            {
                Disk(t, new(.207f+i*.089f,.166f,-.244f),.108f,.045f,Gold);
                Box(t,"Handle mount",new(i*.268f,.582f,0),new(.046f,.104f,.058f),Ink);
            }
            Round(t, "Handle", new(0,.638f,0), new(.61f,.066f,.08f), "8A4529", .028f);
        }

        static void Picture(Transform t)
        {
            Round(t,"Frame",new(0,.337f,0),new(.67f,.67f,.098f),"995433",.028f);
            Box(t,"Border",new(0,.337f,-.052f),new(.576f,.576f,.024f),Ivory);
            Box(t,"Sky",new(0,.337f,-.069f),new(.511f,.514f,.018f),Rose);
            Disk(t,new(-.079f,.382f,-.083f),.241f,.013f,Gold);
            Box(t,"Sea",new(0,.202f,-.092f),new(.511f,.242f,.015f),Teal);
            Box(t,"Sunlight",new(-.076f,.282f,-.1f),new(.139f,.018f,.009f),Ivory);
            Box(t,"Waves",new(-.047f,.213f,-.1f),new(.082f,.016f,.009f),Ivory);
            Round(t,"Foot",new(0,.035f,0),new(.478f,.07f,.317f),"834220",.017f);
        }

        static void Milk(Transform t)
        {
            Round(t,"Milk carton",new(0,.274f,0),new(.386f,.548f,.386f),Ivory,.021f);
            Box(t,"Dairy blue",new(0,.124f,0),new(.39f,.171f,.39f),Blue);
            for(int i=-1; i<=1; i+=2)
                Box(t,"Fold",new(i*.086f,.596f,0),new(.226f,.049f,.387f),Mint)
                    .localEulerAngles = new(0,0,-34*i);
            Box(t,"Seal",new(0,.681f,0),new(.054f,.078f,.382f),Blue);
            Disk(t,new(0,.376f,-.196f),.254f,.016f,Teal);
            Paw(t,new(0,.376f,-.212f),.84f,Ivory);
        }

        static void FortuneCat(Transform t)
        {
            Ball(t,"Belly",new(-.033f,.282f,0),new(.526f,.562f,.524f),"FFCE54");
            Ball(t,"Bib",new(-.033f,.281f,-.053f),new(.458f,.504f,.463f),Ivory);
            Ball(t,"Head",new(-.03f,.605f,0),new(.556f,.448f,.478f), "FFCD53");
            for(int i=-1; i<=1; i+=2)
            {
                Ball(t,"Ear",new(-.03f+i*.174f,.775f,0),new(.164f,.268f,.14f),"FFB134")
                    .localEulerAngles=new(0,0,-i*28);
                Ball(t,"Pink",new(-.03f+i*.174f,.793f,-.056f),new(.081f,.163f,.046f),Coral)
                    .localEulerAngles=new(0,0,-i*28);
                Ball(t,"Eye",new(-.03f+i*.104f,.626f,-.219f),new(.051f,.066f,.026f),Ink);
                Ball(t,"Muzzle",new(-.03f+i*.046f,.54f,-.216f),new(.132f,.09f,.073f),Ivory);
                Ball(t,"Blush",new(-.03f+i*.17f,.556f,-.185f),new(.062f,.027f,.039f),Coral);
                Ball(t,"Foot",new(-.033f+i*.139f,.073f,-.132f),new(.181f,.146f,.206f),Gold);
            }
            Ball(t,"Nose",new(-.03f,.571f,-.254f),new(.054f,.036f,.023f),Ink);
            Cylinder(t,"Collar",new(-.03f,.44f,0),new(.452f,.065f,.45f),Coral);
            Ball(t,"Bell",new(-.03f,.411f,-.237f),Vector3.one*.082f,Gold);
            Disk(t,new(-.064f,.235f,-.28f),.201f,.03f,Gold);
            Box(t,"Coin",new(-.064f,.235f,-.295f),new(.065f,.065f,.01f),"B27835");
            Ball(t,"Raised arm",new(.227f,.406f,-.048f),new(.179f,.417f,.208f),Gold)
                .localEulerAngles = new(0,0,-19);
            Ball(t,"Lucky paw",new(.293f,.606f,-.072f),new(.182f,.2f,.181f),Ivory);
            Paw(t,new(.293f,.606f,-.157f),.56f,Coral);
        }

        static void Carton(Transform root, float scale)
        {
            var t = Node(root,"Parcel",Vector3.zero);
            t.localScale = Vector3.one * scale;
            Round(t,"Cardboard",new(0,.407f,0),new(1.046f,.812f,.91f),"C6874C",.031f);
            Box(t,"Packing tape",new(0,.815f,0),new(.209f,.017f,.913f),"E6B677");
            for(int i=-1; i<=1; i+=2)
            {
                Box(t,"Tape end",new(0,.731f,.454f*i),new(.209f,.167f,.012f),"E6B677");
                Box(t,"Slot",new(.525f*i,.611f,0),new(.007f,.076f,.282f),"663B29");
            }
            Box(t,"Label",new(.254f,.312f,-.458f),new(.327f,.246f,.017f),Ivory);
            for (int i=0;i<5;i++)
                Box(t,"Barcode",new(.171f+i*.04f,.29f,-.468f),new(i%2==0?.026f:.013f,.118f,.008f),Ink);
            Paw(t,new(-.197f,.37f,-.455f),1.69f,"7A422A");
        }

        static Transform Fish(Transform parent, Vector3 point)
        {
            var t = Node(parent,"鲭鱼",point);
            Ball(t,"Mackerel",new(-.066f,.314f,0),new(1.026f,.548f,.361f),"159BDF");
            Ball(t,"Silver belly",new(-.065f,.224f,0),new(.916f,.391f,.352f),"C3F6EF");
            Ball(t,"Dorsal",new(.066f,.53f,0),new(.196f,.313f,.099f),Blue).localEulerAngles = new(0,0,-47);
            for(int i=-1; i<=1; i+=2)
            {
                Ball(t,"Tail fork",new(.476f,.322f+i*.086f,0),new(.153f,.434f,.137f),Blue)
                    .localEulerAngles = new(0,0,-i*47);
                Ball(t,"Eye",new(-.381f,.366f,.139f*i),new(.155f,.158f,.054f),Ivory);
                Ball(t,"Pupil",new(-.397f,.37f,.164f*i),new(.084f,.088f,.026f),Ink);
                Ball(t,"Glint",new(-.416f,.392f,.179f*i),Vector3.one*.029f,"FFFFFF");
                Ball(t,"Side fin",new(.009f,.267f,.18f*i),new(.261f,.124f,.061f),"1A82C9")
                    .localEulerAngles = new(0,0,-26);
            }
            for(int j=-1;j<=1;j++)
                Ball(t,"Stripe",new(.042f+.129f*j,.469f,0),new(.067f,.198f,.331f),Blue)
                    .localEulerAngles = new(0,0,-19);
            return t;
        }

        static Transform Basket(Transform parent)
        {
            var t = Node(parent,"棉花糖猫窝",new(-4,0,-3.7f));
            Turn(t,"Quilted shell","D84438",(0,0),(.91f,0),(1.032f,.027f),(1.117f,.08f),(1.149f,.17f),
                (1.131f,.282f),(1.059f,.337f),(.899f,.309f),(.81f,.215f),(.746f,.061f),(0,.061f));
            Turn(t,"Piping","FFCA7D",(1.13f,.11f),(1.151f,.122f),(1.154f,.148f),(1.146f,.164f));
            Turn(t,"Plush bolster","FF755C",(.817f,.13f),(1.104f,.22f),(1.136f,.285f),(1.11f,.377f),
                (1.057f,.435f),(.969f,.462f),(.881f,.446f),(.815f,.389f),(.776f,.296f),(.781f,.202f),(.817f,.13f));
            Turn(t,"Inner piping",Ivory,(.794f,.351f),(.815f,.392f),(.853f,.426f));
            Ball(t,"Pillow",new(0,.125f,0),new(1.736f,.176f,1.736f),Ivory);
            for(int i=0;i<12;i++)
            {
                var seam = Node(t,"Stitch",Vector3.zero);
                seam.localRotation = Quaternion.Euler(0,i*30,0);
                Ball(seam,"Stitch",new(0,.463f,-.969f),new(.124f,.012f,.028f),Ivory);
                if(i%2 == 0)
                    Ball(seam,"Tuft",new(0,.196f,-.487f),new(.083f,.019f,.083f),"ECB788");
            }
            Round(t,"Tag",new(0,.27f,-1.146f),new(.354f,.287f,.037f),Teal,.018f);
            Paw(t,new(0,.273f,-1.167f),1.063f,Ivory);
            return t;
        }
    }
}
