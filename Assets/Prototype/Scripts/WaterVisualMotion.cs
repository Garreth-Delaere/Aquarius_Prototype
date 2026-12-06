using UnityEngine;
namespace Aquarius.Prototype
{
    public sealed class WaterVisualMotion:MonoBehaviour
    {
        public Renderer surface;
        public Vector2 tiling=Vector2.one;
        public Vector2 flow=new Vector2(.025f,-.2f);
        public Color emission=new Color(.025f,.14f,.18f);
        MaterialPropertyBlock block;
        void Update(){if(surface==null)return;if(block==null)block=new MaterialPropertyBlock();surface.GetPropertyBlock(block);block.SetVector("_BaseMap_ST",new Vector4(tiling.x,tiling.y,Time.time*flow.x,Time.time*flow.y));block.SetColor("_EmissionColor",emission*(.92f+Mathf.Sin(Time.time*.7f)*.08f));surface.SetPropertyBlock(block);}
    }
}
