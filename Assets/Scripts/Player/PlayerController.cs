using UnityEngine;
using UnityEngine.InputSystem; // 确保新版输入系统命名空间正确

[RequireComponent(typeof(Rigidbody))] // 确保物体一定有 Rigidbody
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;

    // 缓存输入变量
    private float inputX = 0f;
    private float inputY = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
       
    void Update()
    {
        inputX = 0f;
        inputY = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputX -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputX += 1f;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputY -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputY += 1f;
            
        }
        
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(inputX,inputY,0f).normalized * speed;
        rb.velocity = new Vector3(movement.x,  movement.y,rb.velocity.z);
    }
}