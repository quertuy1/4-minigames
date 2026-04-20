using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class TV50 : MonoBehaviour, IDragHandler
{
    [Header("Pantalla")]
    public RawImage pantalla;
    public Texture[] canales;
    private int canalActual = 0;

    [Header("Canal correcto")]
    public int canalCorrecto = 2;
    private bool completado = false;

    [Header("Calidad de señal (0 a 1)")]
    [Range(0f, 1f)]
    public float[] calidadCanales;

    [Header("Dial")]
    public float sensibilidad = 0.01f;
    private float acumuladorMovimiento = 0f;
    public float umbralCambioCanal = 20f;

    [Header("Estática")]
    public CanvasGroup estaticaGrupo;

    [Header("Audio")]
    public AudioSource audioEstatica;
    public AudioSource audioDial;
    public AudioSource audioVictoria;

    [Header("UI")]
    public GameObject panelVictoria;

    void Start()
    {
        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        CambiarCanal(0);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (completado) return;

        float delta = eventData.delta.x;

        transform.Rotate(0, 0, -delta);

        acumuladorMovimiento += delta;

        if (Mathf.Abs(acumuladorMovimiento) > umbralCambioCanal)
        {
            int direccion = acumuladorMovimiento > 0 ? 1 : -1;
            CambiarCanal(direccion);
            acumuladorMovimiento = 0;
        }
    }

    void CambiarCanal(int direccion)
    {
        canalActual += direccion;

        if (canalActual >= canales.Length) canalActual = 0;
        if (canalActual < 0) canalActual = canales.Length - 1;

        pantalla.texture = canales[canalActual];

        float calidad = 0f;
        if (canalActual < calidadCanales.Length)
            calidad = calidadCanales[canalActual];

        if (estaticaGrupo != null)
            estaticaGrupo.alpha = 1f - calidad;

        if (audioEstatica != null)
            audioEstatica.volume = 1f - calidad;

        if (audioDial != null)
        {
            audioDial.pitch = Random.Range(0.9f, 1.1f);
            audioDial.Play();
        }

        // ?? DETECTAR VICTORIA
        if (!completado && canalActual == canalCorrecto)
        {
            completado = true;

            if (panelVictoria != null)
                panelVictoria.SetActive(true);

            if (audioVictoria != null)
                audioVictoria.Play();
        }
    }
}