using UnityEngine;
using UnityEngine.SceneManagement;

public class BGManager : MonoBehaviour
{
    public static BGManager Instance;

    [Header("Musica")]
    public AudioSource musica;

    [Header("BGM")]
    public AudioClip MenuBGM;
    public AudioClip JuegoBGM;
    public AudioClip GanadoBGM;
    public AudioClip FalladoBGM;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += CambiarMusica;
    }

    private void Start()
    {
        CambiarMusica(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void CambiarMusica(Scene escena, LoadSceneMode modo)
    {
        AudioClip nuevaMusica = null;

        if (escena.name == "Menu")
            nuevaMusica = MenuBGM;

        else if (escena.name == "1 Jugadores1" ||
                 escena.name == "1 Jugadores2" ||
                 escena.name == "1 Jugadores3" ||
                 escena.name == "1 Jugadores4" ||
                 escena.name == "1 Jugadores5" ||
                 escena.name == "2 Jugadores1" ||
                 escena.name == "2 Jugadores2" ||
                 escena.name == "2 Jugadores3" || 
                 escena.name == "2 Jugadores4" ||
                 escena.name == "2 Jugadores5")
            nuevaMusica = JuegoBGM;


        else if (escena.name == "Ganado")
            nuevaMusica = GanadoBGM;

        else if (escena.name == "Fallado")
            nuevaMusica = FalladoBGM;

        if (musica.clip == nuevaMusica)
            return;

        musica.Stop();
        musica.clip = nuevaMusica;

        if (nuevaMusica != null)
        {
            musica.loop = true;
            musica.Play();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= CambiarMusica;
    }
}
