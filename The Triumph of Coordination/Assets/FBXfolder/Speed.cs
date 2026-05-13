using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// 按住鼠标右键（或 R 键）时，将模型动画设为 0.5 倍速；松开恢复为正常速度。
/// 可与任意带 Animator 的模型配合使用。
/// </summary>
[RequireComponent(typeof(Animator))]
public class AnimationSpeedOnRightClick : MonoBehaviour
{
    [Header("动画速度")]
    [Tooltip("不按住时的正常播放速度（推荐 1）")]
    [SerializeField] [Range(0.1f, 3f)] private float normalSpeed = 1f;

    [Tooltip("按住时的慢速（0.5 = 半速）")]
    [SerializeField] [Range(0.1f, 3f)] private float slowSpeed = 0.5f;

    [Header("引用（可选）")]
    [Tooltip("留空则自动使用当前物体上的 Animator")]
    [SerializeField] private Animator animator;

    [Header("调试")]
    [Tooltip("勾选后运行时会打印一次状态，并在 Console 持续打印输入与速度")]
    [SerializeField] private bool debugLog;

    private float _debugLogTimer;

#if ENABLE_INPUT_SYSTEM
    private InputAction _slowAction;
#endif

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("[AnimationSpeedOnRightClick] 未找到 Animator，请挂载到带 Animator 的物体上或手动指定。", this);
            return;
        }

#if ENABLE_INPUT_SYSTEM
        _slowAction = new InputAction(type: InputActionType.Button);
        _slowAction.AddBinding("<Mouse>/rightButton");
        _slowAction.AddBinding("<Keyboard>/r");
        _slowAction.Enable();
#endif
    }

    private void OnDestroy()
    {
#if ENABLE_INPUT_SYSTEM
        _slowAction?.Dispose();
#endif
    }

    private void Start()
    {
        if (animator != null)
            animator.speed = normalSpeed;

        if (debugLog)
            Debug.Log($"[AnimationSpeedOnRightClick] 已启动. Animator={animator != null}, 物体={gameObject.name}");
    }

    private void LateUpdate()
    {
        if (animator == null) return;

        bool slowInput = IsSlowInputHeld();
        animator.speed = slowInput ? slowSpeed : normalSpeed;

        if (debugLog)
        {
            _debugLogTimer -= Time.deltaTime;
            if (_debugLogTimer <= 0f)
            {
                _debugLogTimer = 0.5f;
                Debug.Log($"[AnimationSpeedOnRightClick] 慢速输入={slowInput}, animator.speed={animator.speed}");
            }
        }
    }

    private bool IsSlowInputHeld()
    {
#if ENABLE_INPUT_SYSTEM
        if (_slowAction != null)
            return _slowAction.IsPressed();
#endif
        return Input.GetMouseButton(1) || Input.GetKey(KeyCode.R);
    }
}

