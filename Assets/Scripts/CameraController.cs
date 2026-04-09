using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    private Vector2 lookDelta;

    [Header("Camera")]
    [SerializeField] private float cameraSensitivity = 120f;
    [SerializeField] private float cameraMaxLook = 80f;

    [Header("Recoil")]
    [SerializeField] private float recoilReturnSpeed = 12f;
    [SerializeField] private float recoilSnappiness = 20f;

    private Vector2 currentRecoil;
    private Vector2 targetRecoil;

    private float xRotation;
    private Transform playerBody;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerBody = transform.parent;
    }

    private void Update()
    {
        CameraMove();
    }

    public void Recoil(float recoilX, float recoilY)
    {
        targetRecoil += new Vector2(recoilX, recoilY);
    }

    private void CameraMove()
    {
        // Мышь
        float mouseX = lookDelta.x * cameraSensitivity * Time.deltaTime;
        float mouseY = lookDelta.y * cameraSensitivity * Time.deltaTime;

        // Recoil
        targetRecoil = Vector2.Lerp(targetRecoil, Vector2.zero, recoilReturnSpeed * Time.deltaTime);
        currentRecoil = Vector2.Lerp(currentRecoil, targetRecoil, recoilSnappiness * Time.deltaTime);

        // Вертикаль
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -cameraMaxLook, cameraMaxLook);

        float finalX = xRotation - currentRecoil.y;
        float finalY = currentRecoil.x;

        // Камера вверх/вниз
        transform.localRotation = Quaternion.Euler(finalX, 0f, 0f);

        // Игрок влево/вправо
        if (playerBody != null)
            playerBody.Rotate(Vector3.up * (mouseX + finalY));

        // Обнуляем input
        lookDelta = Vector2.zero;
    }

    public void Look(InputAction.CallbackContext context)
    {
        lookDelta = context.ReadValue<Vector2>();
    }
}