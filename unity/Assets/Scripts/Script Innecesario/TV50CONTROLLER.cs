using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;


public class TV50 : MonoBehaviour, IDragHandler
{
    [Header("Pantalla")]
    public RawImage pantalla;
    public Texture[] canales;
    private int canalActual = 0;

    [Header("Canal correcto")]
    public int canalCorrecto = 2;
    private bool completado = false;

    [Header("Calidad de señal")]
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

    [Header("Animación")]
    public Animator animator;
    public string triggerVictoria = "Victoria";
    public float duracionAnimacion = 2f;

    [Header("Escena")]
    public string siguienteEscena;

    void Start()
    {
        pantalla.texture = canales[canalActual];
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

        if (!completado && canalActual == canalCorrecto)
        {
            completado = true;
            StartCoroutine(SecuenciaVictoria());
        }
    }

    IEnumerator SecuenciaVictoria()
    {
        if (audioVictoria != null)
            audioVictoria.Play();

        if (animator != null)
            animator.SetTrigger(triggerVictoria);

        yield return new WaitForSeconds(duracionAnimacion);

        SceneManager.LoadScene(siguienteEscena);
    }
}