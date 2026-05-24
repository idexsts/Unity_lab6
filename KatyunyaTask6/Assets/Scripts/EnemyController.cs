using UnityEngine;

// отвечает за движение врага
[RequireComponent(typeof(Rigidbody))] 
public class EnemyController : MonoBehaviour
{
    public Vector3 move = Vector3.forward; // Ќаправление движени€ врага (по умолчанию - вперед)
    public float speed = 1f;               // —корость движени€ врага

    private Rigidbody rb;                  

    // »нициализаци€ при старте
    void Start()
    {
        // ѕолучаем компонент Rigidbody
        rb = GetComponent<Rigidbody>();
        // ”станавливаем начальную скорость движени€ (нормализованный вектор * скорость)
        rb.linearVelocity = move * speed;
    }

    
    void FixedUpdate()
    {
        // ѕолучаем текущую скорость Rigidbody
        Vector3 vel = rb.linearVelocity;
        // –ассчитываем горизонтальную скорость (только X и Z, сохран€€ направление)
        Vector3 horVelocity = move* speed;
        // ѕримен€ем новую скорость, сохран€€ Y-составл€ющую (гравитаци€ или другие силы)
        rb.linearVelocity = new Vector3(horVelocity.x, vel.y, horVelocity.z);
    }
}