using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Sonidos")]
    public AudioSource sonido;

    public AudioClip ClicBoton;
    public AudioClip CajaMove;
    //Si caja se mueve
    public AudioClip Ganado;
    public AudioClip Fallado;
    public AudioClip Colision;

    //Tan ruido ahora no aplica
    public AudioClip Caminando;

    //Si colisiona con algo (jugador o caja) si se puede implementar 
    public AudioClip ToTheNextLevel;

    public AudioClip Sonido_Beep;
    public AudioClip Sonido_Bring;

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
    public void ReproducirSonido(AudioClip clip, float volumen = 1f)
    {
        if (clip != null)
        {
            sonido.PlayOneShot(clip, volumen);
        }
    }

    // Sonido de clic boton
    public void SonidoClicNormal()
    {
        ReproducirSonido(ClicBoton);
    }

    // Sonido de empujar caja
    public void SonidoCaja()
    {
        ReproducirSonido(CajaMove);
    }

    public void SonidoGanado()
    {
        ReproducirSonido(Ganado);
    }

    public void SonidoFallado()
    {
        ReproducirSonido(Fallado, 0.3f);
    }

    public void SonidoColision()
    {
        ReproducirSonido(Colision, 0.3f);
    }

    public void SonidoCaminando()
    {
        ReproducirSonido(Caminando);
    }

    public void SonidoBeep()
    {
        ReproducirSonido(Sonido_Beep);
    }
    public void SonidoBring()
    {
        ReproducirSonido(Sonido_Bring);
    }

    public void SonidoSiguientePagina()
    {
        ReproducirSonido(ToTheNextLevel);
    }
}
