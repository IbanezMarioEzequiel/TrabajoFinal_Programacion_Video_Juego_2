using UnityEngine;

/// <summary>Dibuja el suelo y las coberturas en una sola textura; la física solo necesita los muros.</summary>
public sealed class TerrenoTactico : MonoBehaviour
{
    Texture2D textura;
    Sprite sprite;
    public void Construir(MapaTactico mapa, Color color)
    {
        const int lado=12;
        int ancho=mapa.Ancho*lado, alto=mapa.Alto*lado;
        textura=new Texture2D(ancho,alto,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
        var pixeles=new Color32[ancho*alto];
        for(int y=0;y<mapa.Alto;y++) for(int x=0;x<mapa.Ancho;x++)
        {
            bool muro=mapa.Celda(x,y)=='#';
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
