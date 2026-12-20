using UnityEngine;
using static CatChaos.Art;
using static UnityEngine.Mathf;

namespace CatChaos
{
    /// <summary>Multi-hit set pieces. Local +Z always points from the wall towards the room.</summary>
    public sealed class Mischief
    {
        const string Dark = "24324B", Brass = "FFBB51", Ivory = "FFF0CE", Teal = "1A7383";
        const string Water = "43DCF4", Foam = "EDFFFF";
        const int Hits = 3;

        sealed class Target
        {
            public readonly Transform root;
            public readonly string name, verb;
            public readonly int points;
            public readonly Vector3 impact;
            public readonly Bounds bounds;
            public int hits;
            public float elapsed;
            public bool Done => hits >= Hits;

            public Target(Transform world, string name, string verb, int points,
                Vector3 position, float yaw, Vector3 size, Vector3 impact)
            {
                this.name = name;
                this.verb = verb;
                this.points = points;
                this.impact = impact;
                root = Node(world, name, position);
                root.localRotation = Quaternion.Euler(0,yaw,0);
                bounds = new Bounds(Vector3.up * size.y * .5f, size);
            }

            public bool Reached(Vector3 feet, Vector3 facing, bool strong)
            {
                if (Done || feet.y > bounds.size.y + .57f) return false;
                var local = root.InverseTransformPoint(feet);
                var delta = bounds.ClosestPoint(local) - local;
                delta.y = 0;
                float reach = strong ? 1.94f : 1.12f;
                return delta.sqrMagnitude < reach * reach &&
                    Vector3.Dot(delta, root.InverseTransformDirection(facing)) >= -.08f;
            }
        }

        readonly Target television, aquarium, sofa;
        readonly Target[] targets;
        readonly System.Action<string,int,Vector3,bool> score;
        readonly Transform[] tvCracks = new Transform[Hits];
        readonly Transform[] tankCracks = new Transform[Hits];
        readonly Transform[] clawMarks = new Transform[Hits];
        readonly Transform[] stuffing = new Transform[16];
        readonly Transform[] drops = new Transform[22];
        readonly Transform[] streams = new Transform[5];
        readonly Transform[] bubbles = new Transform[9];
        readonly Transform[] fish = new Transform[3];
        readonly Vector3[] releasedFrom = new Vector3[3];
        readonly Transform tvArt, panel, broadcast, ticker, tank, puddle, splash, lint;
        readonly BoxCollider tvCollider, tankCollider;
        readonly Vector3 tvHome = new(0,1.50f,0);
        float clock;

        public int Total => targets.Length;
        public bool TelevisionFell => television.Done;
        public Transform Television => television.root;
        public Transform Aquarium => aquarium.root;

        public Mischief(Transform world, System.Action<string,int,Vector3,bool> score)
        {
            this.score = score;
            television = new Target(world,"大电视","连拍",550,
                new(-2.32f,0,-5.47f),0,new(2.72f,2.14f,.78f),new(0,1.36f,.09f));
            aquarium = new Target(world,"金鱼缸","连拍",450,
                new(6.23f,0,-1.32f),-90,new(1.82f,1.92f,.86f),new(0,1.27f,.43f));
            sofa = new Target(world,"沙发","抓挠",300,
                new(-5.47f,0,.80f),90,new(4.24f,1.13f,2.06f),new(0,.76f,.72f));
            targets = new[] { television, aquarium, sofa };

            tvArt = Node(Television,"TV furniture",Vector3.zero);
            Stand(tvArt, 2.72f,.73f,.78f,"C88452","7D4B3B");
            Solid(Television,new(0,.365f,0),new(2.72f,.73f,.78f));
            tvCollider = Solid(Television,new(0,1.435f,0),new(2.23f,1.41f,.183f));
            panel = Node(tvArt,"Television",tvHome);
            Round(panel,"Frame",Vector3.zero,new(2.23f,1.28f,.156f),Dark,.078f);
            Round(panel,"Glass",new(0,0,.079f),new(2.124f,1.159f,.022f),"17223A",.01f);
            Ball(panel,"Power",new(.92f,-.612f,.081f),new(.051f,.022f,.017f),"FC5E44");
            foreach (int s in new[] {-1,1})
            {
                Box(tvArt,"Stand",new(.72f*s,.804f,0),new(.034f,.183f,.071f),Dark)
                    .localRotation=Quaternion.Euler(0,0,25*s);
                Round(tvArt,"Foot",new(.76f*s,.746f,0),new(.21f,.036f,.282f),Dark,.012f);
            }
            broadcast=Node(panel,"Sunrise on the bay",new(0,0,.096f));
            ticker=Cartoon(broadcast);

            Stand(Aquarium,1.82f,.873f,.86f,Teal,"184763");
            Solid(Aquarium,new(0,.437f,0),new(1.82f,.874f,.86f));
            tankCollider = Solid(Aquarium,new(0,1.39f,0),new(1.78f,1.05f,.816f));
            tank=Node(Aquarium,"Water column",new(0,1.39f,0));
            BuildTank(tank);
            for (int i=0;i<Hits;i++)
            {
                tvCracks[i] = Crack(panel,i,.19f,1);
                tankCracks[i] = Crack(tank,i,.424f,.785f);
                clawMarks[i] = Rip(sofa.root,i);
                fish[i] = Clownfish(Aquarium,i==1 ? "FFB42B" : i==2 ? "FD7563" : "FF682D");
            }

            puddle = Node(Aquarium,"Little lagoon",new(-.15f,.033f,1.023f));
            Ball(puddle,"Pool",Vector3.zero,new(2.12f,.066f,1.27f),"47C5DF");
            Ball(puddle,"Water",new(0,.014f,0),new(2.01f,.067f,1.16f),Water);
            for (int i=0;i<12;i++)
            {
                float a=i*PI/6;
                Ball(puddle,"Foam",new(.89f*Cos(a),.034f,.47f*Sin(a)),new(.094f,.024f,.062f),Foam);
            }
            splash = Node(Aquarium,"Splash",Vector3.zero);
            for (int i=0;i<streams.Length;i++)
                streams[i] = Ball(splash,"Stream",Vector3.zero,Vector3.one,i%2==0?Water:"76ECFF");
            for (int i=0;i<drops.Length;i++)
                drops[i] = Ball(splash,"Drop",Vector3.zero,new(.085f,.192f,.085f),i%3==0 ? Foam : Water);
            lint=Node(sofa.root,"Loose cotton",Vector3.zero);
            for (int i=0;i<stuffing.Length;i++)
                stuffing[i]=Ball(lint,"Tuft",Vector3.zero,new(.134f,.12f,.153f),i%2==0?Ivory:"FFFCF7");
            ResetAll();
        }

        static void Stand(Transform t,float w,float h,float d,string wood,string inset)
        {
            Round(t,"Base",new(0,.093f,0),new(w-.27f,.185f,d-.26f),inset);
            Round(t,"Sideboard",new(0,h*.53f,0),new(w-.095f,h-.163f,d-.082f),wood);
            Round(t,"Shelf",new(0,h-.055f,0),new(w,.11f,d),"FFCC8C",.043f);
            for (int i=0;i<3;i++)
            {
                float x=(i-1)*(w-.15f)/3;
                Round(t,"Drawer",new(x,h*.51f,d*.5f-.023f),new((w-.25f)/3,h-.313f,.054f),inset,.021f);
                Round(t,"Grip",new(x,h*.55f,d*.5f+.026f),new(.193f,.043f,.051f),Brass,.018f);
            }
        }

        // A miniature landscape in the screen itself, with a whale and drifting clouds.
        static Transform Cartoon(Transform t)
        {
            Box(t,"Sky",Vector3.zero,new(2.12f,1.153f,.009f),"FF9266");
            Ball(t,"Sun",new(.6f,.18f,.012f),new(.603f,.603f,.013f),"FFE76B");
            for(int i=0;i<3;i++)
                Ball(t,"Cloud",new(-.77f+.16f*i,.33f+(i==1?.06f:0),.016f),
                    new(.308f,i==1?.177f:.105f,.014f),Ivory);
            Box(t,"Sea",new(0,-.325f,.022f),new(2.12f,.498f,.013f),"1276AC");
            for(int i=0;i<8;i++)
                Ball(t,"Wave",new(-.9275f+i*.265f,-.101f,.028f),new(.265f,.17f,.013f),"38B7D1");
            var whale=Node(t,"Whale",new(-.15f,-.025f,.052f));
            Ball(whale,"Body",Vector3.zero,new(.80f,.53f,.026f),"29477B");
            Ball(whale,"Tummy",new(0,-.155f,.01f),new(.597f,.21f,.016f),Ivory);
            Ball(whale,"Eye",new(-.221f,.034f,.02f),new(.067f,.077f,.015f),Dark);
            Ball(whale,"Glint",new(-.232f,.046f,.028f),new(.022f,.022f,.008f),Foam);
            Ball(whale,"Blush",new(-.178f,-.027f,.02f),new(.094f,.038f,.01f),"FF8892");
            foreach (int s in new[]{-1,1})
                Ball(whale,"Tail",new(.414f,.078f*s,0),new(.269f,.14f,.015f),"29477B")
                    .localRotation=Quaternion.Euler(0,0,34*s);
            return whale;
        }

        static Transform Crack(Transform parent,int i,float z,float scale)
        {
            var t=Node(parent,"Fracture",new((i==0?-.4f:i==1?.45f:0)*scale,
                (i==0?.09f:i==1?-.11f:.07f)*scale,z));
            t.localScale=Vector3.one*scale;
            for(int j=0;j<6;j++)
            {
                float a=PI*(j/3f+.11f*i);
                var dir=new Vector3(Cos(a),Sin(a),0);
                Vector3 mid=dir*(.089f+.036f*(j%3));
                Vector3 end=dir*(.283f+.059f*((j+i)%3)) + new Vector3(dir.y,-dir.x,0)*.076f;
                Line(t,Vector3.zero,mid,.022f,Foam);
                Line(t,mid,end,.013f,Foam);
                if(j%2==0) Line(t,mid,mid+new Vector3(-dir.y,dir.x,0)*.118f,.011f,Foam);
            }
            return t;
        }

        static void Line(Transform parent, Vector3 start, Vector3 end, float width, string color)
        {
            Vector3 v=end-start;
            Box(parent,"Line",(start+end)*.5f,new(width,width,v.magnitude),color)
                .localRotation=Quaternion.LookRotation(v);
        }

        void BuildTank(Transform t)
        {
            Box(t,"Deep blue",new(0,0,-.375f),new(1.745f,.94f,.035f),"1265A2");
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                Round(t,"Trim",new(0,s*.482f,0),new(1.825f,.092f,.868f),Dark,.035f);
                Box(t,"Side",new(s*.864f,0,0),new(.029f,.934f,.77f),"219BBD");
                Round(t,"Glass",new(s*.858f,0,.394f),new(.058f,.934f,.055f),"98F4FA",.02f);
            }
            Box(t,"Surface",new(0,.406f,0),new(1.74f,.055f,.797f),Water);
            for(int i=0;i<7;i++)
            {
                float x=-.72f+.24f*i;
                Ball(t,"Gravel",new(x,-.39f,.019f),new(.39f,.16f,.717f),i%2==0?"FFC872":"F5AE52");
                for(int j=0;j<2;j++)
                {
                    var frond=Ball(t,"Seaweed",new(x,-.235f,-.229f),new(.08f,.22f+.096f*((i+j)%4),.078f),
                        j==0?"27BFA3":"B0E875");
                    frond.localRotation=Quaternion.Euler(0,0,j==0?18:-15);
                }
            }
            for(int i=0;i<bubbles.Length;i++)
                bubbles[i]=Ball(t,"Bubble",Vector3.zero,Vector3.one*(.033f+.014f*(i%3)),"B1F9F8");
            Line(t,new(.75f,.23f,.407f),new(.54f,.33f,.407f),.028f,Foam);
            Line(t,new(.74f,.13f,.407f),new(.64f,.18f,.407f),.021f,Foam);
        }

        static Transform Clownfish(Transform t,string color)
        {
            var f=Node(t,"Clownfish",Vector3.zero);
            Ball(f,"Scales",Vector3.zero,new(.38f,.221f,.161f),color);
            Ball(f,"Stripe",Vector3.zero,new(.091f,.23f,.166f),Ivory);
            Round(f,"Fin",new(-.209f,0,0),new(.142f,.142f,.057f),color,.027f)
                .localRotation=Quaternion.Euler(0,0,45);
            foreach(int side in new[]{-1,1})
                Ball(f,"Eye",new(.112f,.021f,.064f*side),Vector3.one*.046f,Dark);
            return f;
        }

        // Fit the tears to the three seat cushions, leaving tufts embedded at each edge.
        static Transform Rip(Transform root,int i)
        {
            float x = i==0 ? 0 : i==1 ? -1.194f : 1.194f;
            var patch=Node(root,"Frayed cushion",new(x,.754f,.625f));
            for (int j=-1;j<=1;j++)
            {
                var cut=Node(patch,"Claw mark",new(j*.142f,0,0));
                cut.localRotation=Quaternion.Euler(0,14,0);
                Ball(cut,"Split",Vector3.zero,new(.107f,.019f,.579f),"1C505B");
                Ball(cut,"Lining",new(0,.011f,.023f),new(.059f,.023f,.43f),Ivory);
                Ball(cut,"Cotton",new(-.008f,.026f,.164f),new(.118f,.103f,.139f),"FFF5DC");
                Line(cut,new(-.043f,-.034f,.402f),new(.018f,-.266f,.402f),.038f,"286063");
            }
            return patch;
        }

        public void SetCloseup(bool enabled)
        {
            if (tvArt.gameObject.activeSelf==enabled) tvArt.gameObject.SetActive(!enabled);
        }

        public void ResetAll()
        {
            clock=0;
            for (int i=0;i<Hits;i++)
            {
                Vector3 p = tvCracks[i].localPosition;
                tvCracks[i].localPosition = new(p.x,p.y,.19f);
                tvCracks[i].gameObject.SetActive(false);
                tankCracks[i].gameObject.SetActive(false);
                clawMarks[i].gameObject.SetActive(false);
            }
            foreach (var t in targets)
            {
                t.hits=0;
                t.elapsed=10;
            }
            tvCollider.enabled=tankCollider.enabled=true;
            broadcast.gameObject.SetActive(true);
            tank.gameObject.SetActive(true);
            splash.gameObject.SetActive(false);
            lint.gameObject.SetActive(false);
            puddle.gameObject.SetActive(false);
            Tick(0);
        }

        public string Hint(Vector3 feet)
        {
            foreach(var t in targets)
                if(t.Reached(feet,Vector3.zero,false)) return $"{t.verb}{t.name}  {t.hits}/{Hits}";
            return string.Empty;
        }

        public bool Swipe(Vector3 feet,Vector3 facing,bool strong)
        {
            foreach(var t in targets)
            {
                if(!t.Reached(feet,facing,strong)) continue;
                t.hits=Min(Hits,t.hits+(strong?2:1));
                t.elapsed=0;
                for(int i=0;i<t.hits;i++)
                {
                    var detail = t==television ? tvCracks[i] : t==aquarium ? tankCracks[i] : clawMarks[i];
                    detail.gameObject.SetActive(true);
                }
                if(t==sofa) lint.gameObject.SetActive(true);
                if(t.Done)
                {
                    if(t==television)
                    {
                        tvCollider.enabled=false;
                        broadcast.gameObject.SetActive(false);
                        foreach (var crack in tvCracks)
                        {
                            Vector3 p = crack.localPosition;
                            crack.localPosition = new(p.x,p.y,.094f);
                        }
                    }
                    else if(t==aquarium)
                    {
                        tankCollider.enabled=false;
                        tank.gameObject.SetActive(false);
                        splash.gameObject.SetActive(true);
                        puddle.gameObject.SetActive(true);
                        for(int i=0;i<fish.Length;i++) releasedFrom[i]=fish[i].localPosition;
                    }
                    score(t.name,t.points,t.root.TransformPoint(t.impact),t!=sofa);
                }
                return true;
            }
            return false;
        }

        public void Tick(float dt)
        {
            clock += dt;
            foreach(var t in targets) t.elapsed+=dt;
            AnimateScreen();
            AnimateWater();
            if (lint.gameObject.activeSelf) AnimateLint();
        }

        static float Rattle(float elapsed) => Sin(elapsed*51)*Clamp01(1-elapsed/.29f);

        void AnimateScreen()
        {
            if (!television.Done)
            {
                float jolt=Rattle(television.elapsed);
                panel.localPosition=tvHome;
                panel.localRotation=Quaternion.Euler(2*jolt,0,3*jolt);
                ticker.localPosition=new(-.15f+.24f*Sin(clock*1.5f),-.015f+.06f*Sin(clock*3),.052f);
                if(television.elapsed<.24f) broadcast.gameObject.SetActive(Abs(jolt)<.56f);
                else if(!broadcast.gameObject.activeSelf) broadcast.gameObject.SetActive(true);
                return;
            }
            // Slide off the stand, rock over, then settle face-up on the floor.
            float t=Clamp01(television.elapsed/.62f);
            float lift=t*t;
            panel.localPosition=new(.716f*t, Lerp(tvHome.y,.087f,lift)+.21f*Sin(t*PI),1.035f*t);
            panel.localRotation=Quaternion.Euler(-90*SmoothStep(0,1,t),0,0);
        }

        void AnimateWater()
        {
            if (!aquarium.Done)
            {
                tank.localRotation=Quaternion.Euler(0,0,2*Rattle(aquarium.elapsed));
                for(int i=0;i<bubbles.Length;i++)
                    bubbles[i].localPosition=new((i%3-1)*.642f+.042f*Sin(3*clock+i),
                        -.32f+.67f*Repeat(.48f*clock+.391f*i,1),.243f);
                for(int i=0;i<fish.Length;i++)
                {
                    float a=clock*(1.25f+.24f*i)+2.03f*i;
                    fish[i].localPosition=new(.552f*Sin(a),1.205f+i*.208f+.057f*Sin(2*a),.092f+.096f*Cos(a));
                    fish[i].localRotation=Quaternion.Euler(0,Cos(a)<0?180:0,7*Cos(2*a));
                }
                return;
            }
            float age=aquarium.elapsed;
            puddle.localScale=Vector3.one*SmoothStep(.01f,1,age/.62f);
            if(splash.gameObject.activeSelf)
            {
                for (int i=0;i<streams.Length;i++)
                {
                    float t=Clamp01(age/(.4f+.042f*(i%3)));
                    var lip=new Vector3(.235f*(i-2),1.325f-.54f*t,.32f);
                    var edge=new Vector3(.37f*(i-2),Lerp(1.01f,.03f,t),.57f+.75f*t);
                    float width=.375f*(1-t*t);
                    streams[i].localPosition=(edge+lip)*.5f;
                    streams[i].localScale=new(width,width,(edge-lip).magnitude*Clamp01((1-t)*4));
                    streams[i].localRotation=Quaternion.LookRotation(edge-lip);
                }
                for (int i=0;i<drops.Length;i++)
                {
                    float t=Clamp01(age/(.54f+.06f*(i%5)));
                    Vector3 start=new(.53f*Sin(i*4.13f),1.32f,.4f);
                    Vector3 end=new(1.08f*Sin(i*1.57f),.044f,1.27f+.82f*Cos(i*2.44f));
                    drops[i].localPosition=Vector3.Lerp(start,end,t)+Vector3.up*Sin(t*PI)*(.31f+.21f*(i%4));
                    drops[i].localScale=new Vector3(.104f,.19f,.104f)*Clamp01((1-t)*6);
                }
                if(age>.82f) splash.gameObject.SetActive(false);
            }
            for(int i=0;i<fish.Length;i++)
            {
                float t=Clamp01(age/(.58f+.05f*i));
                float a=age*2+i*PI*2/3;
                // Keep the outer edge clear of the dining chair and keep fins above the floor.
                Vector3 end=new(-.15f+.62f*Sin(a),.143f,1.023f+.221f*Cos(a));
                fish[i].localPosition=Vector3.Lerp(releasedFrom[i],end,t) + Vector3.up*Sin(t*PI)*.47f;
                fish[i].localRotation=Quaternion.Euler(-36*t,Atan2(.221f*Sin(a),.62f*Cos(a))*Rad2Deg,5*Sin(3*a));
            }
        }

        void AnimateLint()
        {
            for (int i=0;i<stuffing.Length;i++)
            {
                float t=Clamp01(sofa.elapsed/(.72f+.08f*(i%5)));
                float x=clawMarks[sofa.hits-1].localPosition.x;
                var end=new Vector3(x+.76f*Sin(3.95f*i),.056f,1.52f+.335f*Cos(i*1.86f));
                stuffing[i].localPosition=Vector3.Lerp(new(x,.817f,.764f),end,t)+Vector3.up*Sin(t*PI)*(.41f+.157f*(i%6));
                stuffing[i].localScale=new Vector3(.134f,.12f,.153f)*Clamp01(4*(1-t));
            }
            if(sofa.elapsed>1.08f) lint.gameObject.SetActive(false);
        }
    }
}
