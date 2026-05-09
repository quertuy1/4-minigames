
using UnityEngine;
using UnityEngine.UI;


public class TV80 : MonoBehaviour
{
    [Header("Pantalla")]
    public Image pantalla;
    public Sprite[] canales;
    private int canalActual = 0;

    [Header("Canal correcto")]
    public int canalCorrecto = 2;
    private bool completado = false;

    [Header("Estática (glitch)")]
    public CanvasGroup estaticaGrupo;
    public float duracionGlitch = 0.2f;
    private float glitchTimer = 0f;

    [Header("Audio")]
    public AudioSource audioTV;        // sonido base (ruido o ambiente)
    public AudioSource audioCambio;    // click canal
    public AudioSource audioVictoria;  // éxito

    [Header("Volumen")]
    public float volumen = 0.5f;
    public float pasoVolumen = 0.1f;

    [Header("UI")]
    public GameObject panelVictoria;

    void Start()
    {
        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        pantalla.sprite = canales[canalActual];

        if (audioTV != null)
            audioTV.volume = volumen;
    }

    void Update()
    {
        // Fade del glitch
        if (glitchTimer > 0)
        {
            glitchTimer -= Time.deltaTime;

            if (estaticaGrupo != null)
                estaticaGrupo.alpha = glitchTimer / duracionGlitch;
        }
    }

    // ?? BOTÓN: AVANZAR CANAL
    public void SiguienteCanal()
    {
        if (completado) return;

        canalActual = (canalActual + 1) % canales.Length;
        AplicarCambioCanal();
    }

    // ?? BOTÓN: RETROCEDER CANAL
    public void CanalAnterior()
    {
        if (completado) return;

        canalActual--;
        if (canalActual < 0) canalActual = canales.Length - 1;

        AplicarCambioCanal();
    }

    // ?? BOTÓN: SUBIR VOLUMEN
    public void SubirVolumen()
    {
        volumen += pasoVolumen;
        volumen = Mathf.Clamp01(volumen);

        if (audioTV != null)
            audioTV.volume = volumen;
    }

    // ?? BOTÓN: BAJAR VOLUMEN
    public void BajarVolumen()
    {
        volumen -= pasoVolumen;
        volumen = Mathf.Clamp01(volumen);

        if (audioTV != null)
            audioTV.volume = volumen;
    }

    // ?? LÓGICA DE CAMBIO
    void AplicarCambioCanal()
    {
        pantalla.sprite = canales[canalActual];

        // Glitch visual
        glitchTimer = duracionGlitch;

        if (estaticaGrupo != null)
            estaticaGrupo.alpha = 1f;

        // Sonido cambio canal
        if (audioCambio != null)
        {
            audioCambio.pitch = Random.Range(0.9f, 1.1f);
            audioCambio.Play();
        }

        Debug.Log("Canal actual: " + canalActual);

        // ?? VICTORIA
        if (canalActual == canalCorrecto)
        {
            completado = true;

            if (panelVictoria != null)
                panelVictoria.SetActive(true);

            if (audioVictoria != null)
                audioVictoria.Play();
        }
    }
}