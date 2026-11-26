using UnityEngine;

public enum Blindaje { Aliado, Explorador, Acorazado, Jefe }

/// <summary>Factory: concentra la silueta, resistencia, velocidad y cadencia de cada clase.</summary>
public static class FabricaBlindados
{
    public static TanqueCampana Crear(Operacion partida, Vector2 punto, Blindaje clase, int mando)
    {
        bool aliado = clase==Blindaje.Aliado;
        int salud = aliado ? 3 : clase==Blindaje.Jefe ? 14 : clase==Blindaje.Acorazado ? 4 : 1;
        float velocidad = aliado ? 4f : clase==Blindaje.Explorador ? 1.9f : 1.25f;
        float intervalo = aliado ? .24f : clase==Blindaje.Jefe ? .88f : 1.35f;
        float lado = clase==Blindaje.Jefe ? .96f : clase==Blindaje.Explorador ? .63f : .79f;
        var cuerpo = new GameObject(clase.ToString());
        cuerpo.transform.SetParent(partida.transform);
        cuerpo.transform.position = punto;
        cuerpo.layer = LayerMask.NameToLayer(aliado ? "Player" : "Enemigo");
        var visual = new GameObject("Torreta").AddComponent<SpriteRenderer>();
        visual.transform.SetParent(cuerpo.transform,false);
        visual.sprite = partida.SpriteTanque;
        visual.transform.localScale = Vector3.one * lado / Mathf.Max(visual.sprite.bounds.size.x,visual.sprite.bounds.size.y);
        visual.sortingOrder = 3;
        visual.color = aliado ? (mando==1 ? new Color(.55f,1f,.95f) : new Color(.75f,1f,.42f)) :
            clase==Blindaje.Jefe ? new Color(1,.28f,.38f) : clase==Blindaje.Acorazado ? new Color(.88f,.59f,1) : new Color(1,.8f,.43f);
        cuerpo.AddComponent<CircleCollider2D>().radius = .32f;
        var tanque = cuerpo.AddComponent<TanqueCampana>();
        tanque.Configurar(partida,visual,clase,mando,salud,velocidad,intervalo);
        return tanque;
    }
}
