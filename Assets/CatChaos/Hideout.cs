using UnityEngine;

namespace CatChaos
{
    // Striped, open boxes are safe spots. The sealed parcels remain kickable toys.
    public sealed class Hideout
    {
        public readonly Transform Box;
        readonly Transform[] lids = new Transform[2];
        float closed;
        public Hideout(Transform parent, Vector3 position, float yaw)
        {
            Box = Art.Node(parent, "Hideaway", position);
            Box.rotation = Quaternion.Euler(0, yaw, 0);
            Art.Solid(Box, new(0, .39f, 0), new(1.12f, .78f, 1.14f));
            Art.Round(Box,"Liner",new(0,.095f,0),new(1.06f,.14f,1.06f),"845032");
            for (int i = 0; i < 4; i++)
            {
                var wall = Art.Node(Box, "Corrugated card", Vector3.zero);
                wall.localRotation = Quaternion.Euler(0, i * 90, 0);
                Art.Round(wall, "Card", new(0,.39f,.545f),new(1.12f,.78f,.055f), "DF9959",.023f);
                Art.Box(wall, "Binding", new(0,.691f,.548f),new(1.13f,.148f,.059f),"258B84");
                Art.Box(wall, "Stitch", new(0,.676f,.551f),new(1.13f,.022f,.059f),"8ADCCD");
                if (i%2 == 0)
                {
                    var lid = lids[i/2] = Art.Node(wall,"Hinge",new(0,.775f,.56f));
                    Art.Round(lid,"Flap",new(0,0,-.2f),new(1.105f,.041f,.42f),"F2C488",.017f);
                    Art.Box(lid,"Tape",new(0,0,-.177f),new(.22f,.043f,.374f),"5EC4AE");
                }
                var badge = Art.Node(wall, "Cat's hideout", new(0,.337f,.581f));
                Art.Round(badge,"Patch",Vector3.zero,new(.53f,.415f,.031f),"FFF1C6");
                Art.Ball(badge,"Pad",new(0,-.044f,.024f),new(.224f,.159f,.035f),"198078");
                for (int j=0; j<4; j++)
                    Art.Ball(badge,"Toe",new((j-1.5f)*.092f,j==0 || j==3 ? .032f : .098f,.025f),
                        new(.066f,.078f,.033f),"198078");
            }
            Fold(false,1);
        }

        public void Fold(bool occupied, float dt)
        {
            closed = Mathf.MoveTowards(closed,occupied ? 1 : 0,dt * 4);
            float t = Mathf.SmoothStep(0,1,closed);
            lids[0].localRotation = Quaternion.Euler(Mathf.Lerp(119,53,t),0,0);
            lids[1].localRotation = Quaternion.Euler(Mathf.Lerp(119,167,t),0,0);
        }
    }
}
