using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreMAnger : MonoBehaviour
{
    [Header("Score manger")]
    public int kill;
    public int enamyKills;
    public Text playerkillcounter;
    public Text enamykillcounter;
    public Text Maincointer;



    private void Awake()
    {
        if (PlayerPrefs.HasKey("kills"))
        {
            kill = PlayerPrefs.GetInt("kills");
        }
        else if (PlayerPrefs.HasKey("Enamykills"))
        {
            enamyKills = PlayerPrefs.GetInt("Enamykills");
        }
    }
    public void Update()
    {
        StartCoroutine(WinOrLose());
    }

    IEnumerator WinOrLose() 
    {
        playerkillcounter.text = "" + kill;
        enamykillcounter.text = "" + enamyKills;
        if (kill > 20)
        {
            Maincointer.text = "Blue team win";
            kill = 0;
            enamyKills = 0;
            PlayerPrefs.SetInt("Kills", 0);
            PlayerPrefs.SetInt("EnemyKills", 0);
            PlayerPrefs.Save();
            Time.timeScale = 0;
            yield return new WaitForSecondsRealtime(5f);
            SceneManager.LoadScene(0);
         
        }
        else if (kill > 20)
        {
            Maincointer.text = "Red team win";
            kill = 0;
            enamyKills = 0;

            PlayerPrefs.SetInt("Kills", 0);
            PlayerPrefs.SetInt("EnemyKills", 0);
            PlayerPrefs.Save();
            Time.timeScale = 0;
            yield return new WaitForSecondsRealtime(5f);
            SceneManager.LoadScene(0);
           
        }
    }
}
