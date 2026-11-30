using UnityEngine;

/// <summary>Dibuja el suelo y las coberturas en una sola textura; la física solo necesita los muros.</summary>
public sealed class TerrenoTactico : MonoBehaviour
{
    Texture2D textura;
    Sprite sprite;
    public void Construir(MapaTactico mapa, Color color, int etapa)
    {
        const int lado=12;
        int ancho=mapa.Ancho*lado, alto=mapa.Alto*lado;
        textura=new Texture2D(ancho,alto,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
        var pixeles=new Color32[ancho*alto];
        for(int y=0;y<mapa.Alto;y++) for(int x=0;x<mapa.Ancho;x++)
        {
            char celda=mapa.Celda(x,y);
            bool muro=celda=='#';
            if(muro)
            {
                var pared=new GameObject("Cobertura");
                pared.layer=LayerMask.NameToLayer("Pared");
                pared.transform.SetParent(transform,false);
                pared.transform.position=new Vector2(x,y);
                pared.AddComponent<BoxCollider2D>();
            }
            for(int v=0;v<lado;v++) for(int u=0;u<lado;u++)
            {
                float luz=muro ? (v==lado-1 ? .93f : u==0 || v==0 ? .33f : .62f) :
                    (u==0 || v==0 ? .18f : ((x+y)%2==0 ? .26f : .28f));
                if(muro && (u==2 || u==9) && (v==2 || v==9)) luz=.84f;
                Color tono=color*luz; tono.a=1;
                // Chapa ondulada, cauces con pasarelas y mampostería de la fortaleza.
                if(etapa==0 && muro)
                    tono=Color.Lerp(tono,new Color(.65f,.42f,.22f),u%4==0?.64f:.25f);
                if(etapa==0 && !muro && y==mapa.Alto/2-1 && v==2 && u<7)
                    tono=new Color(.56f,.49f,.29f);
                if(celda=='~') tono=(v+2*x+y)%7==0 && u<8 ? new Color(.26f,.56f,.63f) : new Color(.12f,.31f,.39f);
                if(celda=='=') tono=(u==0||v<2||v>9) ? new Color(.28f,.24f,.17f) : new Color(.65f,.53f,.31f);
                if(etapa==2 && muro)
                    tono=(v%6==0 || (u+(v<6?0:6))%12==0) ? new Color(.20f,.16f,.22f) : Color.Lerp(tono,new Color(.48f,.40f,.47f),.42f);
                if(etapa==2 && !muro && x==mapa.Ancho/2)
                    tono=(u==1||u==10) ? new Color(.62f,.48f,.24f) : new Color(.32f,.14f,.19f);
                pixeles[(y*lado+v)*ancho+x*lado+u]=tono;
            }
        }
        textura.SetPixels32(pixeles); textura.Apply(false,true);
        sprite=Sprite.Create(textura,new Rect(0,0,ancho,alto),Vector2.zero,lado);
        var suelo=new GameObject("Suelo").AddComponent<SpriteRenderer>();
        suelo.transform.SetParent(transform,false);
        suelo.transform.position=new Vector2(-.5f,-.5f);
        suelo.sprite=sprite; suelo.sortingOrder=-2;
    }
    void OnDestroy() { if(sprite) Destroy(sprite); if(textura) Destroy(textura); }
}
