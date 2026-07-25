using UnityEngine;
using UnityEngine.UI;

public class AmmoCounts : MonoBehaviour
{
    public Text ammunitionText;
    public Text magTExt;


    public static AmmoCounts ammoCounts;
    private void Start()
    {
        ammoCounts = this;
    }
    public void UpdateTextAmmo(int numberwammo)
    {
        ammunitionText.text = "AMMO." + numberwammo;
    }
    public void UpdateMag(int numbermag)
    {
        magTExt.text = "MAGZINES." + numbermag;
    }
}
