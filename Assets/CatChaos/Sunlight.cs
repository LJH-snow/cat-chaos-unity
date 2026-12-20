using UnityEngine;
using UnityEngine.Rendering;

namespace CatChaos
{
    public static class Sunlight
    {
        static void Lamp(Transform parent,string name,Vector3 point,Color color,float range,float power)
        {
            Light light = Art.Node(parent,name,point).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.shadows = LightShadows.None;
            light.range = range;
            light.intensity = power;
            light.color = color;
        }

        public static void Dress(Transform world)
        {
            Lamp(world,"Reading light",new(-5.8f,2.39f,-2.2f),new(1,.67f,.33f),4.1f,2.55f);
            Lamp(world,"Porch light",new(1.6f,2.36f,-4.95f),new(1,.7f,.38f),4.2f,1.52f);
            Lamp(world,"Daylight",new(-.56f,3.61f,4.52f),new(.9f,.96f,1),6,2.12f);
            // A continuous window shadow, also when the camera temporarily cuts the back wall.
            var source = Art.Node(world,"Afternoon sun",new(-.62f,0,6.02f));
            foreach (var pos in new[] { -2.37f,-1.05f,1.05f,2.37f })
                Art.Box(source,"Mullion",new(pos,3,0),new(.081f,3.69f,.1f),"FFF4CC");
            foreach (var height in new[] {1.22f,3.93f,4.82f})
                Art.Box(source,"Transom",new(0,height,0),new(4.84f,.085f,.1f),"FFF4CC");
            foreach (var r in source.GetComponentsInChildren<MeshRenderer>())
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;

            // Softer textiles, varnished oak, lacquer and glazed ceramic react differently to light.
            foreach (var col in new[]{"5FBAB2","4FA5A4","398788","327F81","EF855A","FFD89E","DA8C4F"})
                Art.Mat(col).SetFloat("_Smoothness",.072f);
            foreach (var col in new[]{"43DCF4","47C5DF","149C9E","F65B4A","325DAB","1A7383","FFB52B","372231"})
                Art.Mat(col).SetFloat("_Smoothness",.57f);
            foreach (var col in new[]{"E6A769","E9AD70","E6A264","E19F63","E8AA6D","EDB174","FFC783"})
                Art.Mat(col).SetFloat("_Smoothness",.31f);
        }
    }
}
