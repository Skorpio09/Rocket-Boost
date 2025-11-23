using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotate;
    [SerializeField] float thurstStrenght = 100f;
    [SerializeField] float rotateStrenght = 100f;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField] ParticleSystem leftThrusterParticles;
    [SerializeField] ParticleSystem rightThrusterParticles;

    Rigidbody rb;
    AudioSource audioSource;
    Gamepad gamepad;
    float thrustTime = 0f;
    bool isThrusting = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        thrust.Enable();
        rotate.Enable();
    }

    void FixedUpdate()
    {
        gamepad = Gamepad.current;
        ProcessThrust();
        ProcessRotate();
    }

    void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thurstStrenght * Time.fixedDeltaTime);
            mainEngineParticles.Play();

            if (!audioSource.isPlaying)
                audioSource.PlayOneShot(mainEngine);

            thrustTime += Time.fixedDeltaTime;

            if (gamepad != null)
            {
                if (thrustTime < 1f)
                    gamepad.SetMotorSpeeds(0.3f, 0f);
                else
                    gamepad.SetMotorSpeeds(0.01f, 0f);
            }

            isThrusting = true;
        }
        else
        {
            audioSource.Stop();
            if (gamepad != null)
                gamepad.SetMotorSpeeds(0f, 0f);
            thrustTime = 0f;
            isThrusting = false;
        }
    }

    void ProcessRotate()
    {
        float rotationInput = rotate.ReadValue<float>();

        if (rotationInput < 0)
        {
            ApplyRotation(rotateStrenght);
            rightThrusterParticles.Play();
        }
        else if (rotationInput > 0)
        {
            ApplyRotation(-rotateStrenght);
            leftThrusterParticles.Play();
        }
    }

    void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }

    void OnDisable()
    {
        if (gamepad != null)
            gamepad.SetMotorSpeeds(0f, 0f);
    }
}
