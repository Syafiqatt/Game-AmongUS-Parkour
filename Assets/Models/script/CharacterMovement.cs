using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;
    private bool isGrounded = true;
    
    // Variabel bantu untuk input lompat (agar lebih responsif)
    private bool jumpRequest = false; 

    private float score = 0f;
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public Text scoreText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        if(scoreText != null) scoreText.text = "Score: " + score;
    }

    // Gunakan Update untuk mendeteksi Input (termasuk Lompat)
    void Update()
    {
        // 1. Deteksi Lompat
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequest = true;
        }

        // 2. Cek apakah Score sudah 8
        if (score >= 8)
        {
            FinishGame();
        }
    }

    void FixedUpdate()
    {
        float moveX = 0;
        float moveZ = 0;

        // --- Logika Kamera & Gerak ---
        Camera cam = FindObjectOfType<Camera>();
        if (cam != null)
        {
            Vector3 camForward = cam.transform.forward;
            Vector3 camRight = cam.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            if (Input.GetKey(KeyCode.A)) moveX = -1;
            else if (Input.GetKey(KeyCode.D)) moveX = 1;

            if (Input.GetKey(KeyCode.W)) moveZ = 1;
            else if (Input.GetKey(KeyCode.S)) moveZ = -1;

            Vector3 moveDirection = (camRight * moveX + camForward * moveZ).normalized;

            if (moveDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(moveDirection);
            }

            Vector3 movement = moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);

            bool isMoving = moveX != 0 || moveZ != 0;
            animator.SetBool("isMoving", isMoving);
        }

        // --- Eksekusi Lompat ---
        if (jumpRequest)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("jumpTrigger");
            isGrounded = false;
            jumpRequest = false; 
        }
    }

    // --- LOGIKA UTAMA YANG DITAMBAHKAN ADA DI SINI ---
    private void OnCollisionEnter(Collision collision)
    {
        // Jika menyentuh tanah, reset lompat
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // Jika menyentuh object dengan tag "plane", game selesai
        if (collision.gameObject.CompareTag("plane"))
        {
            FinishGame();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Point"))
        {
            Destroy(other.gameObject);
            addScore();
        }
    }

    void addScore()
    {
        score++;
        if(scoreText != null) scoreText.text = "Score: " + score.ToString();
    }

    // Fungsi khusus untuk menyelesaikan game agar kodenya rapi
    void FinishGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}