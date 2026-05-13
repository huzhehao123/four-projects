using System.Collections.Generic;
using UnityEngine;

public class TriggerExplosionWhenAllArrived : MonoBehaviour
{
    [Header("需要到达的模型")]
    public List<Transform> targets;

    [Header("检测位置（ExplosionPoint）")]
    public Transform explosionPoint;

    [Header("爆炸特效（vfx-easyexplosion）")]
    public ParticleSystem explosionVFX;

    [Header("判定到达的距离阈值")]
    public float arriveDistance = 0.2f;

    private bool explosionTriggered = false;

    void Update()
    {
        if (explosionTriggered) return;
        if (targets == null || targets.Count == 0) return;
        if (explosionPoint == null || explosionVFX == null) return;

        // 打印每帧距离，方便看是不是没到范围
        bool allArrived = true;
        foreach (var t in targets)
        {
            if (t == null) continue;

            float dist = Vector3.Distance(t.position, explosionPoint.position);
            // 关键调试信息
            Debug.Log($"[TriggerExplosion] {t.name} dist = {dist}");

            if (dist > arriveDistance)
            {
                allArrived = false;
            }
        }

        if (!allArrived) return;

        TriggerExplosion();
    }

    private void TriggerExplosion()
    {
        explosionTriggered = true;
        Debug.Log("[TriggerExplosion] 所有模型到达，播放爆炸！");
        explosionVFX.Play();
    }
}
