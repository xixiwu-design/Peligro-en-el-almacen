using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Sonidos")]
    public AudioSource sonido;

    public AudioClip Clic;
    public AudioClip Caja;
    public AudioClip SiguientePagina;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Reproducir un sonido
    public void ReproducirSonido(AudioClip clip)
    {
        if (clip != null)
        {
            sonido.PlayOneShot(clip);
        }
    }

    // Sonido de clic boton
    public void SonidoClicNormal()
    {
        ReproducirSonido(Clic);
    }

    // Sonido de empujar caja
    public void SonidoCaja()
    {
        ReproducirSonido(Caja);
    }

    public void SonidoSiguientePagina()
    {
        ReproducirSonido(SiguientePagina);
    }

}
