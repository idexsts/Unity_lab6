using UnityEngine;

public class EnemyDestroyer : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
         if (other.gameObject.tag == "Enemy") {
            Destroy(other.gameObject);
        }
    }
}
