using UnityEngine;

/// <summary>Una muralla por base. Su volumen intercepta los proyectiles antes que el collider interior.</summary>
public sealed class MuroCampana : MonoBehaviour, IImpactable
{
    public const int Maximo = 3;
    public int Salud { get; private set; } = Maximo;
    Operacion partida;
    SpriteRenderer dibujo;
    BoxCollider2D caja;
    Texture2D textura;
    Sprite sprite;

    public static MuroCampana Rodear(BaseCampana objetivo, Operacion juego)
    {
        var objeto = new GameObject("Muralla de ladrillos");
        objeto.transform.SetParent(juego.transform, true);
        objeto.transform.position = objetivo.Posicion;
        // En la capa de la base para que los asaltantes sigan apuntando hacia ella.
        objeto.layer = objetivo.gameObject.layer;
        var muro = objeto.AddComponent<MuroCampana>();
        muro.partida = juego;
        muro.caja = objeto.AddComponent<BoxCollider2D>();
        muro.caja.size = Vector2.one;
        muro.dibujo = objeto.AddComponent<SpriteRenderer>();
        muro.dibujo.sortingOrder = 2;
        muro.textura = new Texture2D(48,48,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point };
        muro.sprite = Sprite.Create(muro.textura,new Rect(0,0,48,48),new Vector2(.5f,.5f),48,0,SpriteMeshType.FullRect);
        muro.dibujo.sprite = muro.sprite;
        muro.Mostrar(Maximo);
        return muro;
    }
    public void Mostrar(int salud)
    {
        Salud = Mathf.Clamp(salud,0,Maximo);
        caja.enabled = dibujo.enabled = Salud>0;
        if(Salud==0) return;
        var pixeles = new Color32[48*48];
        for(int y=0;y<48;y++) for(int x=0;x<48;x++)
        {
            int borde = Mathf.Min(Mathf.Min(x,47-x),Mathf.Min(y,47-y));
            if(borde>=6) continue;
            bool horizontal = Mathf.Min(y,47-y)<=Mathf.Min(x,47-x);
            int largo = horizontal ? x : y;
            bool junta = borde==0 || borde==3 || (largo+(borde>3?4:0))%9==0;
            bool grieta = Salud<=2 && largo==12+borde/2 || Salud==1 && largo==32-borde/2;
            pixeles[y*48+x] = junta || grieta ? new Color32(69,48,44,255) :
                borde==1 ? new Color32(241,172,122,255) : new Color32(172,99,70,255);
        }
        textura.SetPixels32(pixeles);
        textura.Apply(false);
    }
    public void RecibirImpacto()
    {
        if(partida.Red.Invitado || !partida.EnCombate || Salud==0) return;
        Mostrar(Salud-1);
        partida.Sonar(Salud==0 ? SonidoBT.Explosion : SonidoBT.Impacto);
    }
    void OnDestroy()
    {
        if(sprite) Destroy(sprite);
        if(textura) Destroy(textura);
    }
}