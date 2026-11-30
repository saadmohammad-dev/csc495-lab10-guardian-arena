using UnityEngine;
using UnityEngine.InputSystem;
 
[RequireComponent(typeof(CharacterController))]
public class PrimitivePlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6f;
    public float rotationSpeed = 12f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
 
    private CharacterController controller;
    private float verticalSpeed;
 
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }
 
    private void Update()
    {
        if (CombatGameManager.Instance != null &&
            CombatGameManager.Instance.IsGameOver)
            return;
 
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
 
        float x = (kb.dKey.isPressed ? 1f : 0f) -
                  (kb.aKey.isPressed ? 1f : 0f);
        float z = (kb.wKey.isPressed ? 1f : 0f) -
                  (kb.sKey.isPressed ? 1f : 0f);
 
        Vector3 direction = Vector3.ClampMagnitude(
            new Vector3(x, 0f, z), 1f);
 
        float speed = kb.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
 
        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
 
        if (controller.isGrounded && kb.spaceKey.wasPressedThisFrame)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
 
        verticalSpeed += gravity * Time.deltaTime;
 
        Vector3 motion = direction * speed + Vector3.up * verticalSpeed;
        controller.Move(motion * Time.deltaTime);
 
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation,
                rotationSpeed * Time.deltaTime);
        }
    }
}
