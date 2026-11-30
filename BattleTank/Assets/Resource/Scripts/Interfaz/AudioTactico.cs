using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SonidoBT : byte { Seleccion, Disparo, Impacto, Explosion, VidaExtra, Victoria, Derrota, Alarma, MejoraDano }

/// <summary>Un reproductor persistente para música y otro para efectos superpuestos.</summary>
public sealed class AudioTactico : MonoBehaviour
{
    static AudioTactico instancia;
    AudioSource musica, efectos;
    AudioClip[] banco;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        if (instancia) return;
        var objeto = new GameObject("Audio de BattleTank");
        DontDestroyOnLoad(objeto);
        instancia = objeto.AddComponent<AudioTactico>();
    }
    void Awake()
    {
        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true; musica.volume = .46f; musica.playOnAwake = false;
        efectos = gameObject.AddComponent<AudioSource>();
        string[] nombres = Enum.GetNames(typeof(SonidoBT));
        banco = new AudioClip[nombres.Length];
        for(int i=0;i<nombres.Length;i++) banco[i]=Resources.Load<AudioClip>("AudioBT/"+nombres[i]);
        AudioListener.volume = PlayerPrefs.GetFloat("BT.Volumen", .7f);
        Application.targetFrameRate = 120;
        SceneManager.sceneLoaded += CambiarTema;
    }
    void CambiarTema(Scene escena, LoadSceneMode modo)
    {
        if(modo!=LoadSceneMode.Single) return;
        StopAllCoroutines();
        StartCoroutine(Relevar(escena.name));
    }
    IEnumerator Relevar(string nombre)
    {
        var carga=Resources.LoadAsync<AudioClip>("AudioBT/"+nombre);
        while(musica.isPlaying && musica.volume>0)
        {
            musica.volume=Mathf.MoveTowards(musica.volume,0,Time.unscaledDeltaTime*2);
            yield return null;
        }
        yield return carga;
        musica.Stop(); musica.clip=carga.asset as AudioClip;
        if(!musica.clip) yield break;
        musica.volume=0; musica.Play();
        while(musica.volume<.46f)
        {
            musica.volume=Mathf.MoveTowards(musica.volume,.46f,Time.unscaledDeltaTime);
            yield return null;
        }
    }
    void OnDestroy(){ SceneManager.sceneLoaded-=CambiarTema; }
    public static void Tocar(bool disparo) => Emitir(disparo ? SonidoBT.Disparo : SonidoBT.Seleccion);
    public static void Emitir(SonidoBT sonido)
    {
        if(!instancia) return;
        var clip=instancia.banco[(int)sonido];
        if(clip) instancia.efectos.PlayOneShot(clip,sonido==SonidoBT.Disparo?.65f:1f);
    }
    public static void Volumen(float valor)
    {
        AudioListener.volume = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat("BT.Volumen", AudioListener.volume);
        PlayerPrefs.Save();
    }
}
