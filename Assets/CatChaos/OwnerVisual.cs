using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace CatChaos
{
    // The transform supplied by OwnerAI always stays at the soles. Only the
    // rig bobs, so neither pathfinding nor the viewing arc inherits the gait.
    sealed class OwnerVisual
    {
        const string Skin = "FFBC91", Blush = "F78672", Hair = "613831", Deep = "40262D",
            Auburn = "81443B", Honey = "FFAC39", Sun = "FFD561", Linen = "FFF1CF",
            Trim = "FFF9EB", Teal = "217571", Mint = "4BAA97", Navy = "35435C",
            Sandal = "D76247", Sole = "A34738";
        readonly Transform rig, torso, head, knot, arc;
        readonly Transform[] legs = new Transform[2], knees = new Transform[2], shoes = new Transform[2],
            arms = new Transform[2], elbows = new Transform[2], eyes = new Transform[2], brows = new Transform[2];
        readonly MeshRenderer arcRenderer;
        float cycle, gait, hurry, looking;

        static Transform Joint(Transform t,string name,float x,float y,float z) =>
            Art.Node(t,name,new(x,y,z));
        static Transform Bead(Transform t,float x,float y,float z,float w,float h,float d,string color) =>
            Art.Ball(t,"Detail",new(x,y,z),new(w,h,d),color);
        static Transform Soft(Transform t,float x,float y,float z,float w,float h,float d,string color,float radius=.05f) =>
            Art.Round(t,"Cloth",new(x,y,z),new(w,h,d),color,radius);

        public OwnerVisual(Transform parent,float angle,float range)
        {
            rig = Joint(parent,"Apricot",0,0,0);
            torso = Joint(rig,"Cardigan",0,.76f,0);
            Bead(torso,0,.084f,-.022f,.532f,.387f,.412f,Navy);
            Soft(torso,0,.385f,0,.525f,.58f,.38f,Honey,.17f);
            Bead(torso,0,.538f,0,.65f,.253f,.394f,Honey);
            Bead(torso,0,.682f,0,.19f,.26f,.186f,Skin);
            Bead(torso,0,.61f,0,.36f,.144f,.33f,Linen);
            // Wraparound apron with a pocket, straps, knot and a stitched cat paw.
            Soft(torso,0,.276f,.194f,.42f,.54f,.077f,Teal);
            Soft(torso,0,.105f,.021f,.576f,.28f,.45f,Teal,.123f);
            Soft(torso,0,.141f,.242f,.309f,.155f,.043f,Mint,.02f);
            Soft(torso,0,.202f,.261f,.315f,.027f,.016f,Linen);
            Bead(torso,0,.367f,.235f,.094f,.071f,.018f,Linen);
            for(int k=-3;k<=3;k+=2)
                Bead(torso,k*.021f,.415f+(3-Abs(k))*.014f,.235f,.029f,.039f,.018f,Linen);
            Bead(torso,0,.222f,-.219f,.09f,.09f,.067f,Mint);
            head = Joint(torso,"Head",0,.978f,.032f);
            Bead(head,0,0,.028f,.618f,.602f,.554f,Skin);
            Bead(head,0,.07f,-.051f,.673f,.602f,.601f,Hair);
            Bead(head,0,.191f,-.013f,.673f,.372f,.567f,Hair);
            knot = Joint(head,"Bun",0,.31f,-.169f);
            Bead(knot,0,0,0,.29f,.109f,.251f,Sandal);
            Bead(knot,0,.098f,-.024f,.339f,.264f,.313f,Hair);
            Bead(knot,-.011f,.158f,.021f,.262f,.144f,.223f,Auburn);
            Bead(head,0,-.06f,.307f,.06f,.043f,.048f,"F69C7A");
            Bead(head,0,-.13f,.276f,.055f,.032f,.022f,"9A4A46");
            // Little side-swept fringe and a warm yellow hair clip.
            Bead(head,-.114f,.229f,.19f,.438f,.183f,.172f,Hair).localRotation=Quaternion.Euler(0,0,28);
            Bead(head,.175f,.219f,.178f,.298f,.16f,.158f,Hair).localRotation=Quaternion.Euler(0,0,-41);
            Soft(head,.261f,.144f,.231f,.116f,.034f,.034f,Sun).localRotation=Quaternion.Euler(0,30,25);

            for(int i=0;i<2;i++)
            {
                float s = i*2-1;
                Bead(head,.292f*s,-.03f,.046f,.115f,.152f,.121f,Skin);
                Bead(head,.311f*s,-.101f,.087f,.047f,.052f,.04f,Sun);
                Bead(head,.288f*s,.097f,.078f,.111f,.302f,.174f,Hair);
                Bead(head,.214f*s,-.081f,.216f,.083f,.049f,.031f,Blush).localRotation=Quaternion.Euler(0,37*s,0);
                var eye = eyes[i] = Joint(head,"Eye",s*.121f,-.005f,.286f);
                eye.localRotation=Quaternion.Euler(0,22*s,0);
                Bead(eye,0,0,0,.071f,.093f,.036f,Deep);
                Bead(eye,-.011f,.017f,.017f,.023f,.025f,.012f,Trim);
                brows[i] = Bead(head,s*.119f,.081f,.273f,.081f,.018f,.026f,Hair);
                Soft(torso,s*.182f,.524f,.167f,.067f,.255f,.069f,Teal).localRotation=Quaternion.Euler(-15,0,-s*11);
                Bead(torso,s*.172f,.502f,.237f,.043f,.043f,.023f,Sun);
                Bead(torso,.07f*s,.23f,-.221f,.151f,.09f,.071f,Mint).localRotation=Quaternion.Euler(0,0,s*24);

                arms[i]=Joint(torso,"Sleeve",s*.299f,.54f,0);
                Bead(arms[i],0,-.106f,0,.212f,.385f,.235f,Honey);
                elbows[i]=Joint(arms[i],"Elbow",0,-.246f,0);
                Bead(elbows[i],0,-.097f,0,.202f,.337f,.217f,Honey);
                Soft(elbows[i],0,-.216f,0,.188f,.092f,.186f,Linen,.044f);
                Bead(elbows[i],0,-.299f,0,.146f,.184f,.143f,Skin);
                Bead(elbows[i],-.058f*s,-.271f,.035f,.063f,.102f,.071f,Skin);

                legs[i]=Joint(rig,"Trouser",.142f*s,.763f,0);
                Bead(legs[i],0,-.133f,0,.256f,.513f,.278f,Navy);
                knees[i]=Joint(legs[i],"Knee",0,-.313f,0);
                Soft(knees[i],0,-.108f,0,.223f,.372f,.235f,Navy,.105f);
                Soft(knees[i],0,-.236f,0,.234f,.079f,.245f,"53657D",.038f);
                Bead(knees[i],0,-.298f,.004f,.157f,.181f,.171f,Linen);
                shoes[i]=Joint(knees[i],"Slipper",0,-.322f,0);
                Soft(shoes[i],0,-.094f,.054f,.222f,.066f,.402f,Sole);
                Bead(shoes[i],0,-.047f,.124f,.232f,.167f,.277f,Sandal);
                Bead(shoes[i],0,.003f,.054f,.22f,.083f,.075f,Linen);
            }
            arc = Joint(parent,"Sight",0,.039f,0);
            arcRenderer = MakeArc(angle,range);
        }

        // A single mesh for the dotted rim and two flanks; furniture naturally occludes it.
        MeshRenderer MakeArc(float angle,float range)
        {
            const int Edges = 11, Dashes = 24;
            var vertices = new Vector3[(Edges*2+Dashes)*4];
            var faces = new int[(Edges*2+Dashes)*6];
            int k = 0;
            void Dash(float degrees,float radius,float width,float length)
            {
                Quaternion rot = Quaternion.Euler(0,degrees,0);
                Vector3 center = rot * Vector3.forward * radius;
                Vector3 u = rot * Vector3.right * (.5f*width), v=rot * Vector3.forward * (.5f*length);
                int n=k*4, f=k*6;
                vertices[n]=center-u-v;
                vertices[n+1]=center-u+v;
                vertices[n+2]=center+u+v;
                vertices[n+3]=center+u-v;
                faces[f]=n; faces[f+1]=n+1; faces[f+2]=n+2;
                faces[f+3]=n; faces[f+4]=n+2; faces[f+5]=n+3;
                k++;
            }
            for(int i=0;i<Edges;i++)
            {
                float r=Lerp(.58f,range-.12f,i/(Edges-1f));
                Dash(-angle,r,.044f,.174f);
                Dash(angle,r,.044f,.174f);
            }
            for(int j=0;j<Dashes;j++) Dash(Lerp(-angle,angle,j/(Dashes-1f)),range,.145f,.044f);
            var mesh = new Mesh { name="Sight markers",vertices=vertices,triangles=faces };
            mesh.RecalculateNormals();
            arc.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = arc.gameObject.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.sharedMaterial=Art.Mat(Sun);
            return renderer;
        }

        public void Show(bool show)
        {
            rig.gameObject.SetActive(show);
            arc.gameObject.SetActive(false);
            if (!show) cycle = gait = hurry = looking = 0;
        }

        public void Pose(float clock,float speed,bool scan,bool chase,bool watch,float suspicion,float dt)
        {
            gait = MoveTowards(gait, Clamp01(speed / 2.05f), dt*8);
            hurry = MoveTowards(hurry,chase ? 1 : 0,dt*6);
            looking = MoveTowards(looking,scan ? 1 : 0,dt*4);
            cycle = Repeat(cycle + (9.3f + 3f*hurry)*gait*dt, PI*2);
            float swing = Sin(cycle)*gait;
            float bob = Abs(swing)*.031f;
            rig.localPosition = new Vector3(.018f*swing,-bob,0);
            torso.localRotation = Quaternion.Euler(3+11*hurry,-swing*7,1.5f*swing);
            head.localRotation = Quaternion.Euler(11 + Sin(clock*3)*2, Cos(clock*2.86f)*(3+10*looking),
                -4 - 9*looking + 2*Sin(clock*2.6f));
            knot.localRotation = Quaternion.Euler(13*Sin(cycle*2)*gait,0,3*swing);

            float blink = Clamp01(Abs(Repeat(clock+.12f,3.85f)-2)*14);
            for(int i=0;i<2;i++)
            {
                float s=i*2-1;
                float lift = Max(0,Cos(cycle)*s)*gait;
                float hip = -s*swing*(28+9*hurry)-lift*13;
                float knee = lift*(35+17*hurry);
                legs[i].localRotation = Quaternion.Euler(hip,0,0);
                knees[i].localRotation = Quaternion.Euler(knee,0,0);
                shoes[i].localRotation = Quaternion.Euler(-hip-knee,4*s,0);
                // Keep the planted slipper at floor level as the hips turn.
                var p=shoes[i].position;
                p.y = .127f + lift*(.09f+.04f*hurry);
                shoes[i].position=p;
                float wave=i==1 ? looking : 0;
                arms[i].localRotation = Quaternion.Euler(s*swing*(24+hurry*14)+3-28*wave,
                    0,s*(9+wave*25+hurry*7));
                elbows[i].localRotation = Quaternion.Euler(-18-47*hurry-99*wave,-s*wave*23,0);
                eyes[i].localScale = new Vector3(1,Lerp(.08f,1,blink),1);
                brows[i].localRotation = Quaternion.Euler(0,22*s,s*(15*hurry-6+8*looking));
            }
            if (arc.gameObject.activeSelf != watch) arc.gameObject.SetActive(watch);
            var color = Art.Mat(chase ? "FA4C42" : suspicion > .05f ? "FFA32E" : "FFEA87");
            if (arcRenderer.sharedMaterial != color) arcRenderer.sharedMaterial = color;
        }
    }
}
