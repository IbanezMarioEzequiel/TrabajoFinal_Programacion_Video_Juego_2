using UnityEngine;

/// <summary>Ficha de munición en el mundo. La flecha y el número identifican la mejora y su dueño.</summary>
public sealed class ModuloDeDano : MonoBehaviour
{
    Texture2D textura;
    Sprite sprite;
    Vector2 centro;
    const int Lado=24;
    public static ModuloDeDano Crear(Transform padre,int jugador,Vector2 centro)
    {
        var go=new GameObject("Mejora de daño J"+jugador);
        go.transform.SetParent(padre,false);
        go.transform.position=centro;
        var modulo=go.AddComponent<ModuloDeDano>();
        modulo.centro=centro;
        modulo.Dibujar(jugador);
        return modulo;
    }
    void Dibujar(int id)
    {
        textura=new Texture2D(Lado,Lado,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        var pixeles=new Color32[Lado*Lado];
        Color32 borde=id==1?new Color32(92,234,243,255):new Color32(192,247,96,255);
        string[] numero=id==1 ? new[]{"010","110","010","010","111"} : new[]{"111","001","111","100","111"};
        for(int y=1;y<Lado-1;y++) for(int x=1;x<Lado-1;x++)
        {
            if((x<3 || x>20) && (y<3 || y>20)) continue;
            bool marco=x<=2 || x>=21 || y<=2 || y>=21;
            bool flecha=(x>=6 && x<=8 && y>=6 && y<=14) ||
                (y>=12 && y<=17 && Mathf.Abs(x-7)<=17-y);
            bool cifra=x>=12 && x<18 && y>=7 && y<17 && numero[4-(y-7)/2][(x-12)/2]=='1';
            pixeles[y*Lado+x]=marco?borde:flecha||cifra?new Color32(255,237,165,255):new Color32(25,39,51,255);
        }
        textura.SetPixels32(pixeles); textura.Apply(false,true);
        sprite=Sprite.Create(textura,new Rect(0,0,Lado,Lado),new Vector2(.5f,.5f),28);
        var r=gameObject.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingOrder=6;
    }
    void Update() => transform.position=centro+Vector2.up*(.055f*Mathf.Sin(Time.time*4));
    void OnDestroy(){ if(sprite) Destroy(sprite); if(textura) Destroy(textura); }
}
