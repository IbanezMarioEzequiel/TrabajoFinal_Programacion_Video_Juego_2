using System;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(ConexionRelay), typeof(NetworkManager))]
public class MenuSala : MonoBehaviour
{
    private ConexionRelay conexion;
    private NetworkManager gestor;

    private string codigoIngresado = "";
    private string codigoSala = "";
    private string mensaje = "";
    private bool procesando;

    private void Awake()
    {
        conexion = GetComponent<ConexionRelay>();
        gestor = GetComponent<NetworkManager>();
    }

    private void OnEnable()
    {
        gestor.OnClientStopped += AlDetenerCliente;
    }

    private void OnDisable()
    {
        gestor.OnClientStopped -= AlDetenerCliente;
    }

    private void OnGUI()
    {
        // Cuando ambos jugadores están conectados, liberamos la pantalla.
        if (gestor.IsHost && gestor.ConnectedClientsIds.Count >= 2) return;
        if (!gestor.IsHost && gestor.IsConnectedClient) return;

        GUILayout.BeginArea(new Rect(20, 20, 340, 260), GUI.skin.box);
        GUILayout.Label("BATTLE CITY · DUELO");

        if (gestor.IsHost)
        {
            GUILayout.Label("Compartí este código con tu amigo:");
            GUILayout.Label(codigoSala);

            if (GUILayout.Button("Copiar código"))
                GUIUtility.systemCopyBuffer = codigoSala;

            GUILayout.Label("Esperando al jugador rojo…");
        }
        else if (gestor.IsListening)
        {
            GUILayout.Label("Conectando con el host…");
        }
        else
        {
            GUI.enabled = !procesando;

            if (GUILayout.Button("Crear sala"))
                CrearSala();

            GUILayout.Space(12);
            GUILayout.Label("Código de la sala");
            codigoIngresado = GUILayout.TextField(codigoIngresado, 20);

            if (GUILayout.Button("Unirse"))
                Unirse();

            GUI.enabled = true;
            GUILayout.Label(mensaje);
        }

        GUILayout.EndArea();
    }

    private async void CrearSala()
    {
        if (procesando || gestor.IsListening) return;

        procesando = true;
        mensaje = "Creando sala…";

        try
        {
            codigoSala = await conexion.CrearSala();
        }
        catch (Exception error)
        {
            mensaje = "No se pudo crear la sala. Revisá la Console.";
            Debug.LogException(error);
        }
        finally
        {
            procesando = false;
        }
    }

    private async void Unirse()
    {
        if (procesando || gestor.IsListening) return;

        string codigo = codigoIngresado.Trim().ToUpperInvariant();

        if (codigo.Length == 0)
        {
            mensaje = "Escribí el código que te pasó el host.";
            return;
        }

        procesando = true;
        mensaje = "Buscando la sala…";

        try
        {
            await conexion.Unirse(codigo);
        }
        catch (Exception error)
        {
            mensaje = "No se pudo entrar. Revisá el código y que la sala siga abierta.";
            Debug.LogException(error);
        }
        finally
        {
            procesando = false;
        }
    }

    private void AlDetenerCliente(bool eraHost)
    {
        mensaje = string.IsNullOrWhiteSpace(gestor.DisconnectReason)
            ? "La conexión se cerró."
            : gestor.DisconnectReason;
    }
}