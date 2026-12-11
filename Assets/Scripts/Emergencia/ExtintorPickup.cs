using UnityEngine;

public class ExtintorPickup : MonoBehaviour
{
    [SerializeField] Vector3 posicionLocalEnMano = new Vector3(0.25f, -0.25f, 0.5f);
    [SerializeField] Vector3 rotacionLocalEnMano = new Vector3(0f, 180f, 0f);
    [SerializeField] Vector3 escalaLocalEnMano = new Vector3(0.35f, 0.35f, 0.35f);

    public bool Recogido { get; private set; }

    Vector3 posicionOriginal;
    Quaternion rotacionOriginal;
    Vector3 escalaOriginal;
    Transform parentOriginal;
    bool inicializado;

    void Awake()
    {
        GuardarPosicionOriginal();
    }

    void GuardarPosicionOriginal()
    {
        if (inicializado) return;
        inicializado = true;
        parentOriginal = transform.parent;
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
        escalaOriginal = transform.localScale;
    }

    public float DistanciaAOriginal(Vector3 posicionJugador)
    {
        return Vector3.Distance(posicionJugador, posicionOriginal);
    }

    public void Recoger(Transform parent)
    {
        if (Recogido) return;
        GuardarPosicionOriginal();
        Recogido = true;

        // Desactivar colisiones físicas para que no moleste en mano
        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        transform.SetParent(parent, false);
        transform.localPosition = posicionLocalEnMano;
        transform.localEulerAngles = rotacionLocalEnMano;
        transform.localScale = escalaLocalEnMano;
    }

    public void Devolver()
    {
        if (!Recogido) return;
        Recogido = false;

        transform.SetParent(parentOriginal, true);
        transform.position = posicionOriginal;
        transform.rotation = rotacionOriginal;
        transform.localScale = escalaOriginal;

        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = true;
    }
}
