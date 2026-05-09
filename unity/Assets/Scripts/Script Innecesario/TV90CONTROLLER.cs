using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class TV90Controller : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Slider timeline;
    public float objetivo = 0.5f;

    private float velocidad = 0;

    void Update()
    {
        timeline.value += velocidad * Time.deltaTime;
        timeline.value = Mathf.Clamp01(timeline.value);

        if (Mathf.Abs(timeline.value - objetivo) < 0.02f)
        {
            Debug.Log("¡Punto exacto!");
        }
    }

    // Estos métodos se asignan a botones distintos
    public void RewindDown() => velocidad = -0.3f;
    public void ForwardDown() => velocidad = 0.3f;
    public void Stop() => velocidad = 0;

    public void OnPointerDown(PointerEventData eventData) { }
    public void OnPointerUp(PointerEventData eventData)
    {
        velocidad = 0;
    }
}