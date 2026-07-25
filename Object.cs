using UnityEngine;

public class Object : MonoBehaviour
{
    [SerializeField]
    public float ObjectHealth = 100f;
    public void objectHitDAmge(float amount)
    {
        ObjectHealth -= amount;
        if (ObjectHealth<=0) 
        {
            Die();
        }
    }
    void Die() 
    {
        Destroy(gameObject);
    }
}
