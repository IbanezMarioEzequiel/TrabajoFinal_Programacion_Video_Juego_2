using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

[RequireComponent(typeof(NetworkManager), typeof(UnityTransport))]
public class ConexionRelay : MonoBehaviour
{
    private NetworkManager gestor;
    private UnityTransport transporte;

    private void Awake()
    {
        gestor = GetComponent<NetworkManager>();
        transporte = GetComponent<UnityTransport>();
    }

    private async Task PrepararServicios(string perfil)
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            var opciones = new InitializationOptions();
            opciones.SetProfile(perfil);
            await UnityServices.InitializeAsync(opciones);
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    public async Task<string> CrearSala()
    {
        await PrepararServicios("host");

        // Una plaza adicional: host azul + un invitado rojo.
        var reserva = await RelayService.Instance.CreateAllocationAsync(1);
        string codigo = await RelayService.Instance.GetJoinCodeAsync(reserva.AllocationId);

        transporte.SetRelayServerData(
            AllocationUtils.ToRelayServerData(reserva, "dtls")
        );

        if (!gestor.StartHost())
            throw new InvalidOperationException("No se pudo iniciar el host.");

        return codigo;
    }

    public async Task Unirse(string codigo)
    {
        await PrepararServicios("invitado");

        var reserva = await RelayService.Instance.JoinAllocationAsync(codigo);

        transporte.SetRelayServerData(
            AllocationUtils.ToRelayServerData(reserva, "dtls")
        );

        if (!gestor.StartClient())
            throw new InvalidOperationException("No se pudo iniciar el cliente.");
    }
}