using UnityEngine;

public class followplayer : MonoBehaviour
{
    [SerializeField]
    private GameObject followplayerPrefab;
    private void Update()
    {
        transform.position = followplayerPrefab.transform.position;
    }
}
