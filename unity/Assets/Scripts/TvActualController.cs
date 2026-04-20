using UnityEngine;
using UnityEngine.UI;


public class TVActualController : MonoBehaviour
{
    public string categoriaCorrecta = "Accion";
    public Text resultado;

    public void Elegir(string categoria)
    {
        Handheld.Vibrate();

        if (categoria == categoriaCorrecta)
        {
            resultado.text = "Buena elección";
        }
        else
        {
            resultado.text = "Sigue intentando";
        }
    }
}