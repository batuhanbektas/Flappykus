using UnityEngine;
using UnityEngine.InputSystem;




public class BirdController : MonoBehaviour
{
   [SerializeField]
    float jumpForce = 5f;
    Rigidbody2D bird;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bird = GetComponent<Rigidbody2D>();




    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            bird.linearVelocity = new Vector2(bird.linearVelocity.x, 0);
            bird.AddForce(Vector2.up *jumpForce, ForceMode2D.Impulse);
        }
    }
}
