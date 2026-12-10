
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class Jugador1Controller : MonoBehaviour
{
    [Header("Configuración del jugador")]
    [SerializeField] private float velocidad = 40f;

    [Header("Componentes")]
    [SerializeField] private Rigidbody rb;

    [SerializeField] public Animator animatorController;

    private JugadorColisionController colision;
    private Vector3 direccionMovimiento;
    JugadorColisionController jugadorColisionController;
    bool estaEmpujando = false;
    void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        colision = GetComponent<JugadorColisionController>();

        jugadorColisionController = this.gameObject.GetComponent<JugadorColisionController>();
    }

   void Update()
    {
        if (Keyboard.current == null)
        {
            direccionMovimiento = Vector3.zero;
            return;
        }

    // Leer movimiento WASD
        Moviment();
    }
    void LateUpdate()
    {
        ActualizarAnimacion();
    }

    void Moviment()
    {
        // Movimiento Horizontal A D (X)
        float movimentoHorizontal =
            Keyboard.current.aKey.isPressed ? -1f :
            Keyboard.current.dKey.isPressed ? 1f :
            0f;

        // Movimiento Vertical W S (Z)
        float movimentoVertical =
            Keyboard.current.wKey.isPressed ? 1f :
            Keyboard.current.sKey.isPressed ? -1f :
            0f;

        direccionMovimiento = new Vector3(
            movimentoHorizontal,
            0f,
            movimentoVertical
        ).normalized;
    }

    void ActualizarAnimacion()
    {
        if (animatorController == null || jugadorColisionController == null)
            return;

        // Comprobar si existe movimiento
        bool estaCaminando = direccionMovimiento.sqrMagnitude > 0.001f;

        // Comprobar si realmente está empujando una caja
        bool estaEmpujando = jugadorColisionController.GetEmpujando();

        // Prioridad de animaciones
        bool animacionEmpujar = estaCaminando && estaEmpujando;
        bool animacionCaminar = estaCaminando && !estaEmpujando;

        // Actualizar Animator
        animatorController.SetBool("Caminar", animacionCaminar);
        animatorController.SetBool("Empujar", animacionEmpujar);
    }

    void FixedUpdate()
    {
        colision.PrepararFrame();

        if (direccionMovimiento == Vector3.zero)
            return;

        float distancia = velocidad * Time.fixedDeltaTime;

        bool puedeMoverX = true;
        bool puedeMoverZ = true;

        // Comprobar el eje X
        if (Mathf.Abs(direccionMovimiento.x) > 0.01f)
        {
            Vector3 direccionX = new Vector3(
                Mathf.Sign(direccionMovimiento.x),
                0f,
                0f
            );

            puedeMoverX = colision.PuedeMoverEnDireccion(
                direccionX,
                distancia
            );
        }

        // Comprobar el eje Z
        if (Mathf.Abs(direccionMovimiento.z) > 0.01f)
        {
            Vector3 direccionZ = new Vector3(
                0f,
                0f,
                Mathf.Sign(direccionMovimiento.z)
            );

            puedeMoverZ = colision.PuedeMoverEnDireccion(
                direccionZ,
                distancia
            );
        }

        // Girar según la dirección de entrada
        Quaternion rotacion =
            Quaternion.LookRotation(direccionMovimiento) *
            Quaternion.Euler(0f, 0f, 0f);

        rb.MoveRotation(rotacion);

        // Si está empujando una caja,
        // la caja controla su movimiento.
        if (colision.EstaEmpujandoCaja)
            return;

        // Calcular la velocidad de cada eje
        float velocidadX = 0f;
        float velocidadZ = 0f;

        bool soloHorizontal = Mathf.Abs(direccionMovimiento.x) > 0.01f &&
                      Mathf.Abs(direccionMovimiento.z) < 0.01f;

        bool soloVertical = Mathf.Abs(direccionMovimiento.z) > 0.01f &&
                            Mathf.Abs(direccionMovimiento.x) < 0.01f;

        if (soloHorizontal)
        {
            if (puedeMoverX)
                velocidadX = direccionMovimiento.x;
        }
        else if (soloVertical)
        {
            if (puedeMoverZ)
                velocidadZ = direccionMovimiento.z;
        }
        else
        {
            if (puedeMoverX)
                velocidadX = direccionMovimiento.x;

            if (puedeMoverZ)
                velocidadZ = direccionMovimiento.z;
        }

        Vector3 desplazamiento = new Vector3(
            velocidadX,
            0f,
            velocidadZ
        ) * distancia;

        // Aplicar el movimiento
        if (desplazamiento != Vector3.zero)
        {
            rb.MovePosition(rb.position + desplazamiento);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "CajaMoviDoble")
        {
            Debug.Log("Colisiona con la caja");
        }       
    }
    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "CajaMoviDoble")
        {
            Debug.Log("Deja de colisionar con la caja");
        }       
    }
}
