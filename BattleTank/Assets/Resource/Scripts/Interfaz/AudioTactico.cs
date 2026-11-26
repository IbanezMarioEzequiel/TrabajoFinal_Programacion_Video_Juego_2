using UnityEngine;

/// <summary>Genera una sola vez dos efectos breves y guarda el volumen maestro.</summary>
public sealed class AudioTactico : MonoBehaviour
{
    static AudioSource fuente;
    static AudioClip pulso, disparo;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        var objeto = new GameObject("Audio de BattleTank");
        DontDestroyOnLoad(objeto);
        fuente = objeto.AddComponent<AudioSource>();
        pulso = Crear(480, .07f);
        disparo = Crear(180, .13f);
        AudioListener.volume = PlayerPrefs.GetFloat("BT.Volumen", .7f);
        Application.targetFrameRate = 120;
    }
    static AudioClip Crear(float tono, float segundos)
    {
        const int frecuencia = 22050;
        float[] muestras = new float[(int)(segundos * frecuencia)];
        for (int i=0; i<muestras.Length; i++)
        {
            float t = (float)i / muestras.Length;
            muestras[i] = .22f * (1-t)*(1-t) * Mathf.Sin(2*Mathf.PI*tono*i/frecuencia*(1-.35f*t));
        }
        var clip = AudioClip.Create("Pulso " + tono, muestras.Length, 1, frecuencia, false);
        clip.SetData(muestras, 0);
        return clip;
    }
    public static void Tocar(bool esDisparo)
    {
        if (fuente) fuente.PlayOneShot(esDisparo ? disparo : pulso);
    }
    public static void Volumen(float valor)
    {
        AudioListener.volume = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat("BT.Volumen", AudioListener.volume);
        PlayerPrefs.Save();
    }
}
