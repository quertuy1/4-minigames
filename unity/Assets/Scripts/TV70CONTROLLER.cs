
using UnityEngine;
using UnityEngine.UI;


public class TV70Controller : MonoBehaviour
{
    public Image pantalla;
    public Sprite[] canales;
    public int canalCorrecto = 2;

    private int canalActual = 0;

    public void CambiarCanal()
    {
        canalActual = (canalActual + 1) % canales.Length;
        pantalla.sprite = canales[canalActual];

        Handheld.Vibrate();

        if (canalActual == canalCorrecto)
        {
            Debug.Log("Canal correcto!");
        }
    }
}