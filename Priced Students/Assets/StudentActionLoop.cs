using System.Collections;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class StudentActionLoop : MonoBehaviour
{
    internal const float InstallScanInterval = 1f;

    [Header("Loop")]
    [SerializeField] private float actionDuration = 1.4f;
    [SerializeField] private int nodCount = 3;
    [SerializeField] private int shakeCount = 3;

    [Header("Pose")]
    [SerializeField] private float nodAngle = 12f;
    [SerializeField] private float shakeAngle = 16f;

    [Header("Name Plate")]
    [SerializeField] private Transform namePlate;
    [SerializeField] private Vector3 namePlateOffset = new Vector3(0f, 0.35f, 0f);
    [SerializeField] private bool faceCamera = true;

    private Transform head;
    private Quaternion headBaseLocalRotation;
    private Vector3 plateBaseScale;
    private Vector3 plateWorldOffset;
    private Coroutine actionRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInstall()
    {
        InstallOnLoadedStudents();

        var installer = new GameObject(nameof(StudentActionLoop) + "Installer");
        DontDestroyOnLoad(installer);
        installer.hideFlags = HideFlags.HideAndDontSave;
        installer.AddComponent<StudentActionLoopInstaller>();
    }

    internal static void InstallOnLoadedStudents()
    {
        var students = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        System.Array.Sort(students, (left, right) => GetHierarchyDepth(left).CompareTo(GetHierarchyDepth(right)));
        foreach (var item in students)
        {
            if (!LooksLikeStudentRoot(item))
            {
                continue;
            }

            if (item.GetComponent<StudentActionLoop>() == null)
            {
                var existing = item.GetComponentInParent<StudentActionLoop>();
                if (existing != null)
                {
                    continue;
                }

                existing = item.GetComponentInChildren<StudentActionLoop>();
                if (existing != null)
                {
                    continue;
                }

                item.gameObject.AddComponent<StudentActionLoop>();
            }
        }
    }

    private static int GetHierarchyDepth(Transform item)
    {
        var depth = 0;
        while (item.parent != null)
        {
            depth++;
            item = item.parent;
        }

        return depth;
    }

    private static bool LooksLikeStudentRoot(Transform item)
    {
        if (item.GetComponent<StudentActionLoopInstaller>() != null)
        {
            return false;
        }

        var hasStudentLayer = item.gameObject.layer == LayerMask.NameToLayer("Student");
        var hasStudentPrefabName = LooksLikeStudentName(item.name) && !string.Equals(item.name, "Student", System.StringComparison.OrdinalIgnoreCase);
        if (!hasStudentPrefabName && !hasStudentLayer)
        {
            return false;
        }

        var hasOwnModelAnchor = item.GetComponent<BoxCollider>() != null
            || item.GetComponent<Animator>() != null
            || item.GetComponent<SkinnedMeshRenderer>() != null;

        return hasOwnModelAnchor
            || item.GetComponentInChildren<SkinnedMeshRenderer>() != null
            || item.GetComponentInChildren<Animator>() != null;
    }

    private static bool LooksLikeStudentName(string objectName)
    {
        var lowerName = objectName.ToLowerInvariant();
        return lowerName.Contains("student")
            || lowerName.Contains("council")
            || lowerName.Contains("yanderesimulator");
    }

    private void Awake()
    {
        head = FindHead();
        if (head != null)
        {
            headBaseLocalRotation = head.localRotation;
        }

        if (namePlate == null)
        {
            namePlate = FindNamePlate();
        }

        if (namePlate != null)
        {
            plateBaseScale = namePlate.localScale;
            plateWorldOffset = namePlate.position - GetPlateFollowPoint();
        }
    }

    private void OnEnable()
    {
        StudentActionLoopInstaller.ActionTick += PlaySyncedAction;
    }

    private void OnDisable()
    {
        StudentActionLoopInstaller.ActionTick -= PlaySyncedAction;

        if (actionRoutine != null)
        {
            StopCoroutine(actionRoutine);
            actionRoutine = null;
        }

        if (head != null)
        {
            head.localRotation = headBaseLocalRotation;
        }
    }

    private void LateUpdate()
    {
        KeepNamePlateAligned();
    }

    private void PlaySyncedAction(bool nod)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (actionRoutine != null)
        {
            StopCoroutine(actionRoutine);
        }

        actionRoutine = StartCoroutine(nod ? Nod() : ShakeHead());
    }

    public IEnumerator Nod()
    {
        if (head == null)
        {
            yield break;
        }

        yield return RepeatHeadMotion(Vector3.right, nodAngle, actionDuration, nodCount);
    }

    public IEnumerator ShakeHead()
    {
        if (head == null)
        {
            yield break;
        }

        yield return RepeatHeadMotion(GetHeadLocalAxis(GetStudentUp()), shakeAngle, actionDuration, shakeCount);
    }

    private IEnumerator RepeatHeadMotion(Vector3 axis, float angle, float duration, int count)
    {
        count = Mathf.Max(1, count);
        var cycleDuration = duration / count;

        for (var i = 0; i < count; i++)
        {
            yield return RotateHeadTo(axis, angle, cycleDuration * 0.25f);
            yield return RotateHeadTo(axis, -angle, cycleDuration * 0.5f);
            yield return RotateHeadTo(axis, 0f, cycleDuration * 0.25f);
        }

        head.localRotation = headBaseLocalRotation;
        actionRoutine = null;
    }

    private IEnumerator RotateHeadTo(Vector3 axis, float angle, float duration)
    {
        var startRotation = head.localRotation;
        var targetRotation = headBaseLocalRotation * Quaternion.AngleAxis(angle, axis);
        var time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            var phase = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / duration));
            head.localRotation = Quaternion.Slerp(startRotation, targetRotation, phase);
            yield return null;
        }

        head.localRotation = targetRotation;
    }

    private Vector3 GetHeadLocalAxis(Vector3 worldAxis)
    {
        if (head.parent != null)
        {
            return head.parent.InverseTransformDirection(worldAxis).normalized;
        }

        return transform.InverseTransformDirection(worldAxis).normalized;
    }

    private Vector3 GetStudentUp()
    {
        var colliderItem = GetComponentInChildren<BoxCollider>();
        if (colliderItem != null && colliderItem.size.z > colliderItem.size.y)
        {
            return colliderItem.transform.TransformDirection(Vector3.forward).normalized;
        }

        return transform.up;
    }

    private Transform FindHead()
    {
        var animator = GetComponentInChildren<Animator>();
        if (animator != null && animator.isHuman)
        {
            var humanHead = animator.GetBoneTransform(HumanBodyBones.Head);
            if (humanHead != null)
            {
                return humanHead;
            }
        }

        foreach (var child in GetComponentsInChildren<Transform>(true))
        {
            var lowerName = child.name.ToLowerInvariant();
            if (lowerName.Contains("head"))
            {
                return child;
            }
        }

        return transform;
    }

    private Transform FindNamePlate()
    {
        var tmpText = GetComponentInChildren<TMP_Text>(true);
        if (tmpText == null)
        {
            return null;
        }

        return tmpText.transform.parent != null ? tmpText.transform.parent : tmpText.transform;
    }

    private Vector3 GetPlateFollowPoint()
    {
        if (head != null)
        {
            return head.position;
        }

        var bounds = new Bounds(transform.position, Vector3.zero);
        var hasBounds = false;
        foreach (var rendererItem in GetComponentsInChildren<Renderer>(true))
        {
            if (!hasBounds)
            {
                bounds = rendererItem.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(rendererItem.bounds);
            }
        }

        return hasBounds ? bounds.center + Vector3.up * bounds.extents.y : transform.position;
    }

    private void KeepNamePlateAligned()
    {
        if (namePlate == null)
        {
            return;
        }

        var followPoint = GetPlateFollowPoint();
        var offset = plateWorldOffset.sqrMagnitude > 0.0001f ? plateWorldOffset : namePlateOffset;
        namePlate.position = followPoint + offset;
        namePlate.localScale = plateBaseScale;

        if (faceCamera && Camera.main != null)
        {
            var direction = namePlate.position - Camera.main.transform.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                namePlate.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }
    }
}

public class StudentActionLoopInstaller : MonoBehaviour
{
    public static event System.Action<bool> ActionTick;

    [SerializeField] private Vector2 repeatDelayRange = new Vector2(2f, 3.5f);
    private bool nextActionIsNod = true;

    private IEnumerator Start()
    {
        StartCoroutine(SyncedActionLoop());

        while (true)
        {
            StudentActionLoop.InstallOnLoadedStudents();
            yield return new WaitForSeconds(StudentActionLoop.InstallScanInterval);
        }
    }

    private IEnumerator SyncedActionLoop()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(repeatDelayRange.x, repeatDelayRange.y));
            ActionTick?.Invoke(nextActionIsNod);
            nextActionIsNod = !nextActionIsNod;
        }
    }
}
