using UnityEngine;
using UnityEngine.SceneManagement;
using static PanelTactico;

/// <summary>Presenta blindaje individual, vidas compartidas y el resultado de cada operación.</summary>
public sealed class PanelCampana : MonoBehaviour
{
    Operacion partida;
    public void Preparar(Operacion operacion) => partida=operacion;
    void OnGUI()
    {
        var anterior=GUI.matrix;
        Iniciar();
        Bloque(new Rect(0,0,940,43),Fondo);
        Texto(new Rect(10,6,222,31),partida.Titulo,2);
        Texto(new Rect(230,6,195,31),"VIDAS   "+SesionCampana.Vidas+"     BAJAS   "+SesionCampana.Bajas,2);
        string salud="";
        for(int i=0;i<partida.Aliados.Count;i++) salud+="J"+(i+1)+"   "+partida.Aliados[i].Salud+"/3    ";
        Texto(new Rect(432,6,190,31),salud,2);
        Texto(new Rect(625,6,178,31),"RESTANTES   "+partida.Restantes,2);
        if(Boton(new Rect(818,0,122,40),"Menú")) partida.Salir();
        Bloque(new Rect(8,45,384,29),Fondo);
        string dano="DAÑO   J1 ×"+SesionCampana.Dano(1);
        if(partida.Aliados.Count==2) dano+="   J2 ×"+SesionCampana.Dano(2);
        Texto(new Rect(14,45,384,29),"MURO   "+partida.Muro.Salud+"/3     BASE   "+partida.Base.Salud+"/3     "+dano,2);
        var botines=partida.Botines;
        if(botines.EnRecogida && !partida.Detenida)
        {
            string quien=botines.Pendientes==3 ? "J1 y J2" : botines.Falta(1)?"J1":"J2";
            Bloque(new Rect(112,502,716,56),Fondo);
            Texto(new Rect(130,511,680,40),"Sector despejado · "+quien+", recogé tu módulo numerado (+1 daño).");
        }
        if(!botines.EnRecogida && !partida.Jefe && !partida.RecompensaVisible)
        {
            string pista=partida.Etapa==0 ? "DEPÓSITO  /  Usá los contenedores como cobertura." :
                partida.Etapa==1 ? "CANALES  /  Cruzá por las pasarelas para mantener la velocidad." :
                "CIUDADELA  /  Abrite paso hasta el comandante.";
            Texto(new Rect(12,532,790,32),pista,2);
        }
        if(partida.Jefe) Texto(new Rect(20,528,350,34),"JEFE   /   BLINDAJE   "+partida.Jefe.Salud+"/14",2);
        if(!botines.EnRecogida && partida.RecompensaVisible) Texto(new Rect(365,530,270,30),"+1 VIDA   /   CINCO BAJAS",2);
        if(partida.Detenida)
        {
            Bloque(new Rect(165,175,610,210),Fondo);
            string resultado=partida.Victoria ? (partida.Etapa==2 ? "Victoria final" : "Sector liberado") : partida.Base.Salud==0 ? "Base destruida" : "Fin de partida";
            Texto(new Rect(190,185,570,85),resultado,0);
            if(partida.Victoria && partida.Etapa<2) Texto(new Rect(192,297,552,52),"Mejoras instaladas. Avanzando…");
            else if(partida.Red.Invitado) Texto(new Rect(192,297,552,52),"Esperando al anfitrión…");
            else if(Boton(new Rect(192,297,552,52),"Nueva campaña")) partida.Continuar();
        }
        GUI.matrix=anterior;
    }
}
