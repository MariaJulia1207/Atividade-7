using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement_TopDown : MonoBehaviour
{
        [SerializeField] private float moveSpeed = 5f;
        private Rigidbody2D rb;
        private Vector2 movement;
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            rb.linearVelocity = movement * moveSpeed;
        }
        public void OnMove(InputAction.CallbackContext context)
        {
            movement = context.ReadValue<Vector2>();
        }
}