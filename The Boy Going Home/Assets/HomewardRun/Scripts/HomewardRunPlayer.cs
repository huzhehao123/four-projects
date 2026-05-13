using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HomewardRun
{
    [RequireComponent(typeof(Rigidbody))]
    public class HomewardRunPlayer : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float moveSpeed = 5.8f;
        [SerializeField] float strafeSpeed = 4.2f;
        [SerializeField] float acceleration = 18f;
        [SerializeField] float inputResponse = 12f;
        [SerializeField] float depthLimit = 2.85f;
        [SerializeField] float minX = -24.5f;
        [SerializeField] float maxX = 54.5f;

        [Header("Wind")]
        [SerializeField] float windRange = 7f;
        [SerializeField] float windRadius = 2.8f;
        [SerializeField] float windStrength = 18f;
        [SerializeField] ParticleSystem windParticles;
        [SerializeField] ParticleSystem fallParticles;
        [SerializeField] Transform visualRoot;
        [SerializeField] HomewardBoyAnimator boyAnimator;
        [SerializeField] float turnSpeed = 5.5f;

        Rigidbody body;
        Collider playerCollider;
        Vector3 spawnPosition;
        Quaternion spawnRotation;
        float facingSign = 1f;
        float windCooldown;
        float fallTimer;
        float celebrateTimer;
        bool falling;
        bool celebrating;
        Vector2 input;

        public Vector3 FacingDirection { get; private set; } = Vector3.right;
        public float GroundSpeed => new Vector2(body.velocity.x, body.velocity.z).magnitude;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.useGravity = false;
            playerCollider = GetComponent<Collider>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        void Update()
        {
            if (celebrating)
            {
                celebrateTimer -= Time.deltaTime;
                if (boyAnimator != null)
                {
                    boyAnimator.SetMotion(0f, 0f, false, celebrateTimer > 1.15f);
                }
                return;
            }

            if (falling)
            {
                fallTimer -= Time.deltaTime;
                if (fallTimer <= 0f)
                {
                    ResetToStart();
                }
                return;
            }

            Vector2 targetInput = Vector2.ClampMagnitude(new Vector2(ReadHorizontal(), ReadDepth()), 1f);
            input = Vector2.MoveTowards(input, targetInput, inputResponse * Time.deltaTime);

            if (input.x > 0.05f)
            {
                FacingDirection = Vector3.right;
            }
            else if (input.x < -0.05f)
            {
                FacingDirection = Vector3.left;
            }

            if (windParticles != null)
            {
                windParticles.transform.localPosition = Vector3.up * 1.15f + FacingDirection * 0.65f;
            }

            if (visualRoot != null)
            {
                facingSign = Mathf.MoveTowards(facingSign, FacingDirection.x >= 0f ? 1f : -1f, Time.deltaTime * turnSpeed);
                float eased = Mathf.SmoothStep(-1f, 1f, (facingSign + 1f) * 0.5f);
                float yaw = Mathf.Lerp(180f, 0f, (eased + 1f) * 0.5f);
                visualRoot.localRotation = Quaternion.Euler(0f, yaw, 0f);
            }

            if (boyAnimator != null)
            {
                boyAnimator.SetMotion(GroundSpeed, input.magnitude, windCooldown > 0.3f, false);
            }

            windCooldown -= Time.deltaTime;
            if (WasWindPressed() && windCooldown <= 0f)
            {
                CastWind();
                windCooldown = 0.45f;
            }

            if (WasResetPressed())
            {
                ResetToStart();
            }
        }

        void FixedUpdate()
        {
            if (celebrating)
            {
                body.velocity = Vector3.zero;
                return;
            }

            if (falling)
            {
                body.AddForce(Vector3.down * 18f, ForceMode.Acceleration);
                return;
            }

            float weatherSlow = Mathf.Lerp(1f, 0.72f, HomewardWeatherDirector.FogSeverity);
            weatherSlow *= Mathf.Lerp(1f, 0.86f, HomewardWeatherDirector.StormSeverity);
            float gustDrift = Mathf.Abs(input.x) > 0.05f ? HomewardWeatherDirector.GustSideForce : 0f;
            Vector3 desired = new Vector3(input.x * moveSpeed * weatherSlow, 0f, input.y * strafeSpeed * weatherSlow + gustDrift);
            body.velocity = Vector3.MoveTowards(body.velocity, desired, acceleration * Time.fixedDeltaTime);

            Vector3 position = body.position;
            float clampedX = Mathf.Clamp(position.x, minX, maxX);
            if (!Mathf.Approximately(position.x, clampedX))
            {
                body.velocity = new Vector3(0f, body.velocity.y, body.velocity.z);
                position.x = clampedX;
            }
            position.y = spawnPosition.y;
            float clampedZ = Mathf.Clamp(position.z, -depthLimit, depthLimit);
            if (!Mathf.Approximately(position.z, clampedZ))
            {
                body.velocity = new Vector3(body.velocity.x, body.velocity.y, 0f);
                position.z = clampedZ;
            }
            body.position = position;
        }

        void CastWind()
        {
            if (windParticles != null)
            {
                windParticles.transform.rotation = Quaternion.LookRotation(FacingDirection, Vector3.up);
                windParticles.Play(true);
            }

            Vector3 origin = transform.position + Vector3.up * 1.1f + FacingDirection * 0.6f;
            float effectiveWindStrength = windStrength * Mathf.Lerp(0.88f, 1.32f, HomewardWeatherDirector.StormSeverity);
            Collider[] hits = Physics.OverlapSphere(origin + FacingDirection * (windRange * 0.5f), windRange);
            for (int i = 0; i < hits.Length; i++)
            {
                WindableObstacle obstacle = hits[i].GetComponentInParent<WindableObstacle>();
                if (obstacle == null)
                {
                    continue;
                }

                Vector3 toObstacle = obstacle.transform.position - origin;
                if (Vector3.Dot(FacingDirection, toObstacle.normalized) < 0.25f)
                {
                    continue;
                }

                float distance = Vector3.Distance(origin, obstacle.transform.position);
                if (distance > windRange || Mathf.Abs(toObstacle.z) > windRadius)
                {
                    continue;
                }

                obstacle.ReceiveWind(FacingDirection, effectiveWindStrength, transform.position);
            }
        }

        public void ResetToStart()
        {
            falling = false;
            celebrating = false;
            fallTimer = 0f;
            celebrateTimer = 0f;
            input = Vector2.zero;
            if (playerCollider != null)
            {
                playerCollider.enabled = true;
            }
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.useGravity = false;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            FallHazard.RandomizeAll();
        }

        public void BeginFall(Vector3 pushDirection)
        {
            if (falling)
            {
                return;
            }

            falling = true;
            fallTimer = 1.85f;
            input = Vector2.zero;
            if (fallParticles != null)
            {
                fallParticles.transform.position = transform.position + Vector3.up * 0.3f;
                fallParticles.Play(true);
            }
            HomewardScreenEffects.PulseFall();
            if (playerCollider != null)
            {
                playerCollider.enabled = false;
            }
            body.useGravity = true;
            body.velocity = pushDirection.normalized * 1.8f + Vector3.down * 5.5f;
            body.angularVelocity = new Vector3(0f, 0f, -4f);
        }

        public void CelebrateHome()
        {
            if (celebrating || falling)
            {
                return;
            }

            celebrating = true;
            celebrateTimer = 2.2f;
            input = Vector2.zero;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            HomewardScreenEffects.PulseCelebrate();
        }

        static float ReadHorizontal()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null)
            {
                return 0f;
            }

            float value = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                value -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                value += 1f;
            }

            return value;
#else
            return Input.GetAxisRaw("Horizontal");
#endif
        }

        static float ReadDepth()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null)
            {
                return 0f;
            }

            float value = 0f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                value -= 1f;
            }

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                value += 1f;
            }

            return value;
#else
            return Input.GetAxisRaw("Vertical");
#endif
        }

        static bool WasWindPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }

        static bool WasResetPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.R);
#endif
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.CompareTag("Hazard"))
            {
                BeginFall(Vector3.down + FacingDirection * 0.25f);
            }
        }
    }
}

