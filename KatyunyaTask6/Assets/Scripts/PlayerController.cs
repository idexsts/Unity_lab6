using UnityEngine;

// Класс PlayerController управляет перемещением и прыжками игрока
[RequireComponent(typeof(Rigidbody))] // Обязательно требует компонент Rigidbody на объекте
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;       // Скорость перемещения игрока
    public float jumpForce = 7f;       // Сила прыжка игрока

    private Rigidbody rb;              // Ссылка на компонент Rigidbody
    private Vector3 moveInput;         // Вектор ввода для перемещения
    private bool isGrounded;           // Флаг, указывающий, находится ли игрок на земле

    void Start()
    {
        // Получаем компонент Rigidbody при старте
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        // Нормализуем вектор, чтобы диагональное движение не было быстрее
        moveInput = new Vector3(horizontal, 0f, vertical).normalized;

        // Проверяем нажатие пробела и наличие земли под ногами
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }
    }

    void FixedUpdate()
    {
        // Получаем текущую скорость Rigidbody
        Vector3 velocity = rb.linearVelocity;
        // Рассчитываем целевую скорость только по X и Z (горизонтальное движение)
        Vector3 targetVelocity = moveInput * moveSpeed;
        // Применяем новую скорость, сохраняя текущую Y-составляющую (гравитация и прыжок)
        rb.linearVelocity = new Vector3(targetVelocity.x, velocity.y, targetVelocity.z);
    }

    // Обработчик соприкосновений
    private void OnCollisionEnter(Collision collision)
    {
        // Если столкнулись с объектом с тегом "Stair", игрок на земле
        if (collision.gameObject.CompareTag("Stair"))
        {
            isGrounded = true;
        }
        // Если столкнулись с финишем, выводим сообщение в консоль
        else if (collision.gameObject.CompareTag("Finish"))
        {
            Debug.Log("SUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUU");
        }
        // Если столкнулись с врагом, сбрасываем позицию игрока
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            rb.linearVelocity = Vector3.zero; 
            transform.position = new Vector3(0, 0.55f, -2.5f); // Телепортация на старт
        }
    }
}