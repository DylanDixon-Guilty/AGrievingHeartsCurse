using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// Handles player movement in the real world (Ethan's House) along with interactions with reference objects and the scrapbook
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private MenuFunctions _menuFunctions;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float gravity = -9f;
    [SerializeField] private float jumpHeight = 2f;

    [Header("Camera")]
    public float mouseSensitivity = 2f;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Scrapbook Interaction")]
    [SerializeField] private Camera interactionCamera;
    [SerializeField] private LayerMask scrapbookLayer;

    [Header("Reference Pickup")]
    [SerializeField] private LayerMask lootableLayer;

    [Header("Pickup Prompt")]
    [SerializeField] private GameObject pickupPrompt;
    [SerializeField] private TMP_Text pickupPromptText;

    private CharacterController _characterController;
    private float verticalVelocity;
    private float cameraPitch;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start()
    {
        pickupPrompt.SetActive(false);
    }

    private void Update()
    {
        LookAround();
        MovePlayer();
        HandleCursor();

        ReferencePickupPrompt();

        if (!ReferencePickupInteraction())
        {
            ScrapbookInteraction();
        }
    }

    /// <summary>
    /// Move the player based on WASD
    /// </summary>
    private void MovePlayer()
    {
        Vector2 _movementInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                _movementInput.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                _movementInput.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                _movementInput.x += 1f;

            if (Keyboard.current.aKey.isPressed)
                _movementInput.x -= 1f;
        }

        _movementInput = Vector2.ClampMagnitude(_movementInput, 1f);

        Vector3 _movement = transform.right * _movementInput.x + transform.forward * _movementInput.y;

        if (_characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (_characterController.isGrounded && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        _movement.y = verticalVelocity;
        _characterController.Move(_movement * moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Move the camera based on the mouse
    /// </summary>
    private void LookAround()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        Vector2 _mouseDelta = Mouse.current.delta.ReadValue();

        float _mouseX = _mouseDelta.x * mouseSensitivity;
        float _mouseY = _mouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up * _mouseX);

        cameraPitch -= _mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }

    /// <summary>
    /// If the player presses Escape, unlock the mouse
    /// </summary>
    private void HandleCursor()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && _menuFunctions.isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked && !_menuFunctions.isPaused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (Cursor.lockState != CursorLockMode.Locked && Keyboard.current.escapeKey.wasPressedThisFrame && !_menuFunctions.isPaused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>
    /// Displays a prompt when the player looks at a reference object
    /// </summary>
    private void ReferencePickupPrompt()
    {
        if (pickupPrompt == null || pickupPromptText == null ||
            interactionCamera == null || Mouse.current == null)
        {
            return;
        }

        Ray ray = interactionCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, lootableLayer))
        {
            ReferencePickup _referencePickup = hit.collider.GetComponentInParent<ReferencePickup>();

            if (_referencePickup != null)
            {
                pickupPromptText.text = "Pick Up " + _referencePickup.ItemName;
                pickupPrompt.SetActive(true);
                return;
            }
        }

        pickupPrompt.SetActive(false);
    }

    /// <summary>
    /// Handles picking up reference objects in Ethan's House
    /// </summary>
    private bool ReferencePickupInteraction()
    {
        if (Mouse.current == null || interactionCamera == null)
        {
            return false;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return false;
        }

        Ray ray = interactionCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, lootableLayer))
        {
            ReferencePickup _referencePickup = hit.collider.GetComponentInParent<ReferencePickup>();

            if (_referencePickup != null)
            {
                _referencePickup.PickUpReference();
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// Handles when the player clicks on the scrapbook
    /// </summary>
    private void ScrapbookInteraction()
    {
        if (Mouse.current == null || interactionCamera == null)
        {
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Ray ray = interactionCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, scrapbookLayer))
        {
            ReturnToScrapbook();
        }
    }

    /// <summary>
    /// Send the player back to the scene they came from when going to Ethan'sHouse
    /// </summary>
    private void ReturnToScrapbook()
    {
        if (GameSession.Instance == null)
        {
            Debug.LogWarning("PlayerController: GameSession was not found.");
            return;
        }

        string _returnScene = GameSession.Instance.ReturnScene;

        if (string.IsNullOrWhiteSpace(_returnScene))
        {
            Debug.LogWarning("PlayerController: No scrapbook return scene has been saved.");
            return;
        }

        Time.timeScale = 1.0f;
        _menuFunctions.isPaused = false;
        LoadingScreen.LoadScene(_returnScene);
    }
}