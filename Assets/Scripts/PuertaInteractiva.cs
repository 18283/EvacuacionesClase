using UnityEngine;

public class PuertaInteractiva : MonoBehaviour
{
    public float distanciaInteraccion = 3f;
    public KeyCode tecla = KeyCode.E;
    public float anguloAbierto = 90f;
    public float velocidad = 3f;
    public Vector3 eje = Vector3.up;

    private bool abierta = false;
    private Quaternion rotacionCerrada;
    private Quaternion rotacionAbierta;
    private Quaternion rotacionObjetivo;
    private Collider col;

    void Start()
    {
        rotacionCerrada = transform.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(eje.normalized * anguloAbierto);
        rotacionObjetivo = rotacionCerrada;
        col = GetComponent<Collider>();
        if (col == null) col = GetComponentInChildren<Collider>();
    }

    void Update()
    {
        if (Input.GetKeyDown(tecla))
        {
            TryToggle();
        }
        transform.localRotation = Quaternion.Slerp(transform.localRotation, rotacionObjetivo, Time.deltaTime * velocidad);
    }

    private void TryToggle()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, distanciaInteraccion))
        {
            if (hit.collider == col || hit.collider.transform.IsChildOf(transform) || hit.collider.transform == transform)
            {
                abierta = !abierta;
                rotacionObjetivo = abierta ? rotacionAbierta : rotacionCerrada;
            }
        }
    }
}
