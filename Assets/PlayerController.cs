using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移動與跳躍")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("地面偵測")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("場景名稱")]
    public string clearSceneName = "ClearScene";

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    private bool isGrounded;
    private bool isClearing = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 左右方向鍵輸入
        moveInput = Input.GetAxisRaw("Horizontal");

        // 依左右方向翻轉角色
        if (moveInput > 0.01f)
        {
            transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);
        }
        else if (moveInput < -0.01f)
        {
            transform.localScale = new Vector3(-1f, transform.localScale.y, transform.localScale.z);
        }

        // 地面檢查（若未指定 groundCheck，可先退化成判斷垂直速度接近 0）
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else
        {
            isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
        }

        // Space 鍵使用 AddForce 跳躍
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 更新走路動畫
        if (anim != null)
        {
            anim.SetBool("isWalking", Mathf.Abs(moveInput) > 0.01f);
        }
    }

    void FixedUpdate()
    {
        // 同步左右移動速度，保留原本的 y 軸物理速度
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isClearing) return;

        if (other.CompareTag("Flag"))
        {
            isClearing = true;
            SceneManager.LoadScene(clearSceneName);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}