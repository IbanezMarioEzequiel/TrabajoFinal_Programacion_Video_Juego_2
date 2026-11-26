using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Estado compartido entre mapas. Una partida nueva siempre comienza desde cero.</summary>
public static class SesionCampana
{
    public static readonly string[] Escenas = { "Deposito", "Canales", "Ciudadela" };
    public static bool Cooperativo { get; private set; }
    public static int Vidas { get; private set; } = 3;
    public static int Bajas { get; private set; }
    public static void Nueva(bool cooperativo)
    {
        Reiniciar(cooperativo);
        SceneManager.LoadScene(Escenas[0]);
    }
    public static void Replicar(int vidas,int bajas) { Vidas=vidas; Bajas=bajas; }
    public static void Reiniciar(bool cooperativo)
    {
        Cooperativo = cooperativo;
        Vidas = 3;
        Bajas = 0;
    }
    public static bool RegistrarBaja()
    {
        Bajas++;
        if (Bajas % 5 != 0) return false;
        Vidas++;
        return true;
    }
    public static void PerderVida() => Vidas = Mathf.Max(0, Vidas - 1);
}
