using UnityEngine;
using UnityEngine.UI;

public class healthbar : MonoBehaviour
{
    [SerializeField]
    private Slider Healthslider;
    public void GiveFullHealth(float  health) 
    {
        Healthslider.maxValue = health;
        Healthslider.value = health;
    }
    public void  setHealth(float health)
    {
        Healthslider.value = health;
    }
}
