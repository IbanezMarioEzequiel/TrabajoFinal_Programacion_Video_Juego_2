using UnityEngine;

/// <summary>Escala el mismo plano de interfaz a cualquier relación de aspecto.</summary>
public static class PanelTactico
{
    public static readonly Color Fondo = new Color32(15, 23, 25, 255);
    public static readonly Color Panel = new Color32(31, 45, 47, 255);
    public static readonly Color Acento = new Color32(191, 231, 126, 255);
    public static readonly Color Claro = new Color32(232, 240, 225, 255);
    static GUIStyle titulo, normal, micro;
    public static void Iniciar()
    {
        float escala = Mathf.Min(Screen.width / 940f, Screen.height / 570f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 940*escala)/2,
            (Screen.height - 570*escala)/2), Quaternion.identity, new Vector3(escala, escala, 1));
        if (titulo != null) return;
        titulo = Estilo(54, FontStyle.Bold, Claro);
        normal = Estilo(20, FontStyle.Normal, Claro);
        micro = Estilo(15, FontStyle.Bold, Acento);
    }
    static GUIStyle Estilo(int puntos, FontStyle peso, Color color)
    {
        var estilo = new GUIStyle(GUI.skin.label) { fontSize = puntos, fontStyle = peso, wordWrap = true };
        estilo.normal.textColor = color;
        return estilo;
    }
    public static void Bloque(Rect r, Color color) => GUI.DrawTexture(r, Texture2D.whiteTexture,
        ScaleMode.StretchToFill, true, 0, color, 0, 0);
    public static void Texto(Rect r, string texto, int nivel = 1) =>
        GUI.Label(r, texto, nivel == 0 ? titulo : nivel == 2 ? micro : normal);
    public static bool Boton(Rect r, string texto)
    {
        bool pulsa = GUI.Button(r, GUIContent.none, GUIStyle.none);
        Bloque(r, r.Contains(Event.current.mousePosition) && GUI.enabled ? new Color32(59,81,70,255) : Panel);
        Bloque(new Rect(r.x,r.y,3,r.height), Acento);
        Texto(new Rect(r.x+14,r.y+6,r.width-20,r.height-6), texto);
        if (pulsa) AudioTactico.Tocar(false);
        return pulsa;
    }
}
