using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 680f;   // 跳躍力
    public float moveSpeed = 4f;     // 左右移動速度
    Rigidbody2D rigid2D;
    Animator animator;
    float size;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        size = transform.localScale.x;
    }

    void Update()
    {
        int key = 0;
        bool jump = false;
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.rightArrowKey.isPressed) key = 1;
            if (kb.leftArrowKey.isPressed) key = -1;
            jump = kb.spaceKey.wasPressedThisFrame;
        }
#else
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;
        jump = Input.GetKeyDown(KeyCode.Space);
#endif

        // 跳躍：Y 方向速度接近 0（站在雲上）才能跳
        if (jump && Mathf.Abs(rigid2D.linearVelocity.y) < 0.01f)
            rigid2D.AddForce(transform.up * jumpForce);

        // 左右移動
        rigid2D.linearVelocity = new Vector2(key * moveSpeed, rigid2D.linearVelocity.y);

        // 依方向翻轉
        if (key != 0) transform.localScale = new Vector3(key * size, size, 1f);

        // 走路動畫：移動時播放，停下就暫停
        animator.speed = Mathf.Abs(rigid2D.linearVelocity.x) / moveSpeed;

        // 掉出場景就重來
        if (transform.position.y < -10f)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 碰到終點旗（Trigger）→ 切換到過關畫面
    void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene("ClearScene");
    }
}