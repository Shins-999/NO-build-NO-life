using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    // public float moveSpeed = 5f;
    public float minX = -45f;
    public float maxX = 45f;
    public float minY = -20f;
    public float maxY = 20f;
    Animator animator;
    Rigidbody2D rb;
    private PlayerStatsManager playerStatsManager; // PlayerStatsManager コンポーネントへの参照


    void Start()
    {
        playerStatsManager = GetComponent<PlayerStatsManager>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        float moveInputHorizontal = Input.GetAxisRaw("Horizontal");
        float moveInputVertical = Input.GetAxisRaw("Vertical");
        Vector2 moveDirection = new Vector2(moveInputHorizontal, moveInputVertical).normalized;
        rb.linearVelocity = moveDirection * PlayerStatsManager.instance.MoveSpeed;

        // プレイヤーの位置を制限範囲内にClampする
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
    void Update()
    {
        float moveInputHorizontal = Input.GetAxisRaw("Horizontal");
        float moveInputVertical = Input.GetAxisRaw("Vertical");
        Vector2 moveDirection = new Vector2(moveInputHorizontal, moveInputVertical).normalized;
        // キャラクターが動いているかどうかをAnimatorに伝える
        if (moveDirection.magnitude > 0.1f) // 移動方向のベクトルが少しでもあれば歩行中とみなす
        {
            animator.SetBool("IsWalking", true);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }
}