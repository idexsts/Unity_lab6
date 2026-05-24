using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    

    public GameObject Enemy; // кого спавним
    public Transform target; // относительно чего будем спавнить врагов
    public float intervalToSpawn = 2f; // временной промежуток между появлением врагов
    public float rangeToSpawn = 2f;

    void Start()
    {
        // запускаем повторяющийся вызов метода SpawnObject с задержкой 0 секунд,
        // а интервалом intervalToSpawn секунд
        InvokeRepeating(nameof(SpawnObject), 0f, intervalToSpawn);
    }

    // Update is called once per frame
    void SpawnObject()
    {
        Vector3 pos = target.position; // смещение к тому, относильно чего спавним

        pos += new Vector3(
            Random.Range(-rangeToSpawn, rangeToSpawn),
            0.55f,
            0);

        

        // создает: что - enemy, где - pos, с каким поворотом - Quaternion.identity(нулевой кватернион, т.е без поворота); 
        Instantiate(Enemy, pos, Quaternion.identity);
    }
}
