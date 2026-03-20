using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public float gravityModifier;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;

    public AudioClip jumpSfx;
    public AudioClip crashSfx;

    private Rigidbody rb;
    private InputAction jumpAction;

    private int jumpCount;
    public int maxJumps = 2;

    private Animator playerAnim;
    private AudioSource playerAudio;

    public bool gameOver = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }

    void Start()
    {
        Physics.gravity = new Vector3(0, -9.81f * gravityModifier, 0);

        jumpAction = InputSystem.actions.FindAction("Jump");
        jumpAction.Enable();

        jumpCount = 0;
        gameOver = false;
    }

    void Update()
    {
        if (jumpAction.WasPressedThisFrame() && jumpCount < maxJumps && !gameOver)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z); // ÃÕà«çµáÃ§µ¡
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            jumpCount++;

            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSfx);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0; // ÃÕà«çµàÁ×èÍáµÐ¾×é¹
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over!");
            gameOver = true;

            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);

            explosionParticle.Play();
            dirtParticle.Stop();
            playerAudio.PlayOneShot(crashSfx);
        }
    }
}