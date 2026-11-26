using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using static PanelTactico;

[RequireComponent(typeof(ConexionRelay), typeof(NetworkManager))]
public class MenuSala : MonoBehaviour
{
    ConexionRelay conexion;
    NetworkManager gestor;
    bool sala, ocupado, regresar, duelo;
    public void Salir() => regresar = true;
    string entrada = "", codigo = "", mensaje = "";
    void Awake()
    {
        conexion = GetComponent<ConexionRelay>();
        gestor = GetComponent<NetworkManager>();
        gestor.OnClientStopped += Desconectado;
        gestor.OnClientDisconnectCallback += AlSalirJugador;
    }
    void OnDestroy()
    {
        if (!gestor) return;
        gestor.OnClientStopped -= Desconectado;
        gestor.OnClientDisconnectCallback -= AlSalirJugador;
    }
    void AlSalirJugador(ulong id)
    {
        if (SceneManager.GetActiveScene().name != "Menu") regresar = true;
    }
    void Update()
    {
        if (!regresar) return;
        if (gestor.ShutdownInProgress) return;
        if (gestor.IsListening) { gestor.Shutdown(); return; }
        Destroy(gameObject);
        SceneManager.LoadScene("Menu");
        regresar = false;
    }
    void Desconectado(bool host) { mensaje = string.IsNullOrEmpty(gestor.DisconnectReason) ? "Se cerró la conexión." : gestor.DisconnectReason; codigo = ""; }
    void OnGUI()
    {
        if (SceneManager.GetActiveScene().name != "Menu")
        {
            if (SceneManager.GetActiveScene().name == "PruevaRed" && GUI.Button(new Rect(Screen.width-118,12,106,32), "Salir del duelo")) regresar = true;
            return;
        }
        var anterior = GUI.matrix;
        Iniciar();
        Bloque(new Rect(0,0,940,570), Fondo);
        Texto(new Rect(42,42,370,35), "OPERACIONES   /   BLINDADOS", 2);
        Texto(new Rect(39,91,470,84), "BATTLE TANK", 0);
        Bloque(new Rect(42,190,52,4), Acento);
        Texto(new Rect(42,223,360,95), sala ? (duelo ? "Duelo PvP. Destruí la base del rival." : "Campaña por código. Dos tanques, un equipo y vidas compartidas.") : "Tres operaciones. Una reserva de vidas. Abrite paso hasta la Ciudadela.");
        Texto(new Rect(42,367,365,75), sala ? "Cada jugador usa WASD + Espacio en su equipo." : "J1   WASD + Espacio\nJ2   Flechas + Enter");
        Texto(new Rect(42,465,280,32), "VOLUMEN   " + Mathf.RoundToInt(AudioListener.volume*100) + "%", 2);
        if (Boton(new Rect(42,502,62,43),"−")) AudioTactico.Volumen(AudioListener.volume-.1f);
        if (Boton(new Rect(112,502,62,43),"+")) AudioTactico.Volumen(AudioListener.volume+.1f);
        if (sala) MostrarSala(); else MostrarModos();
        GUI.matrix = anterior;
    }
    void MostrarModos()
    {
        Texto(new Rect(480,114,405,30),"NUEVA PARTIDA",2);
        if (Boton(new Rect(480,165,410,54),"Solitario")) AbrirCampana(false);
        if (Boton(new Rect(480,237,410,54),"Multijugador local · Cooperativo")) AbrirCampana(true);
        if (Boton(new Rect(480,309,410,54),"Campaña por código")) ElegirSala(false);
        if (Boton(new Rect(480,381,410,54),"Duelo PvP por código")) ElegirSala(true);
    }
    void ElegirSala(bool esDuelo)
    {
        duelo=esDuelo; sala=true; entrada=codigo=mensaje="";
        GetComponent<InicioDueloRed>().Configurar(esDuelo);
    }
    void AbrirCampana(bool local)
    {
        // NetworkManager persiste entre escenas mientras se juega en red.
        Destroy(gameObject);
        SesionCampana.Nueva(local);
    }
    void MostrarSala()
    {
        Texto(new Rect(480,73,410,32),duelo ? "DUELO PVP" : "CAMPAÑA COOPERATIVA",2);
        GUI.enabled = !ocupado;
        if (gestor.IsHost)
        {
            Texto(new Rect(480,134,410,70),codigo,0);
            if (Boton(new Rect(480,226,410,48),"Copiar código")) GUIUtility.systemCopyBuffer = codigo;
            Texto(new Rect(480,295,410,50),"Esperando al segundo tanque…");
        }
        else if (!gestor.IsListening)
        {
            if (Boton(new Rect(480,130,410,48),"Crear sala")) Conectar(true);
            Texto(new Rect(480,208,410,32),"CÓDIGO DE INVITACIÓN",2);
            entrada = GUI.TextField(new Rect(480,248,410,34),entrada,12);
            if (Boton(new Rect(480,304,410,48),"Unirse a la sala")) Conectar(false);
        }
        Texto(new Rect(480,365,410,78),mensaje);
        if (Boton(new Rect(480,469,410,48),"Volver"))
        {
            if (gestor.IsListening) gestor.Shutdown();
            sala = false;
            mensaje = "";
        }
        GUI.enabled = true;
    }
    async void Conectar(bool crear)
    {
        if (ocupado || gestor.IsListening) return;
        string clave = entrada.Trim().ToUpperInvariant();
        if (!crear && clave.Length == 0) { mensaje = "Ingresá el código que recibiste."; return; }
        ocupado = true;
        mensaje = "Conectando…";
        try
        {
            if (crear) codigo = await conexion.CrearSala();
            else await conexion.Unirse(clave);
            mensaje = crear ? "" : "Esperando al anfitrión…";
        }
        catch (Exception error) { mensaje = "Revisá la conexión y el código de sala."; Debug.LogException(error); }
        finally { ocupado = false; }
    }
}
