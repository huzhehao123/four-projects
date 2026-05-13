using UnityEngine;

namespace HomewardRun
{
    public class HomewardBoyAnimator : MonoBehaviour
    {
        [SerializeField] Transform body;
        [SerializeField] Transform head;
        [SerializeField] Transform backpack;
        [SerializeField] Transform leftArm;
        [SerializeField] Transform rightArm;
        [SerializeField] Transform leftLeg;
        [SerializeField] Transform rightLeg;
        [SerializeField] Transform leftShoe;
        [SerializeField] Transform rightShoe;
        [SerializeField] Transform[] hairSpikes;

        Vector3 bodyStart;
        Vector3 headStart;
        Vector3 backpackStart;
        Vector3 bodyStartScale;
        Vector3 headStartScale;
        Quaternion bodyStartRotation;
        Quaternion headStartRotation;
        Quaternion backpackStartRotation;
        Quaternion leftArmStart;
        Quaternion rightArmStart;
        Quaternion leftLegStart;
        Quaternion rightLegStart;
        float speed;
        float inputAmount;
        float stepTime;
        bool windPulse;
        bool celebrating;

        void Awake()
        {
            bodyStart = body != null ? body.localPosition : Vector3.zero;
            headStart = head != null ? head.localPosition : Vector3.zero;
            backpackStart = backpack != null ? backpack.localPosition : Vector3.zero;
            bodyStartScale = body != null ? body.localScale : Vector3.one;
            headStartScale = head != null ? head.localScale : Vector3.one;
            bodyStartRotation = body != null ? body.localRotation : Quaternion.identity;
            headStartRotation = head != null ? head.localRotation : Quaternion.identity;
            backpackStartRotation = backpack != null ? backpack.localRotation : Quaternion.identity;
            leftArmStart = leftArm != null ? leftArm.localRotation : Quaternion.identity;
            rightArmStart = rightArm != null ? rightArm.localRotation : Quaternion.identity;
            leftLegStart = leftLeg != null ? leftLeg.localRotation : Quaternion.identity;
            rightLegStart = rightLeg != null ? rightLeg.localRotation : Quaternion.identity;
        }

        public void SetMotion(float groundSpeed, float input, bool castingWind)
        {
            SetMotion(groundSpeed, input, castingWind, false);
        }

        public void SetMotion(float groundSpeed, float input, bool castingWind, bool celebrate)
        {
            speed = Mathf.Lerp(speed, groundSpeed, Time.deltaTime * 10f);
            inputAmount = Mathf.Lerp(inputAmount, input, Time.deltaTime * 12f);
            windPulse = castingWind;
            celebrating = celebrate;
        }

        void LateUpdate()
        {
            float walk = Mathf.Clamp01(speed / 3.2f) * inputAmount;
            float celebrateAmount = celebrating ? 1f : 0f;
            stepTime += Time.deltaTime * Mathf.Lerp(3f, 8.5f, Mathf.Max(walk, celebrateAmount));
            float sine = Mathf.Sin(stepTime);
            float cosine = Mathf.Cos(stepTime);
            float bob = Mathf.Abs(sine) * 0.045f * walk;
            float stepLift = Mathf.Max(0f, sine) * walk;

            if (body != null)
            {
                float windLean = windPulse ? -5.5f : 0f;
                float strideLean = Mathf.Abs(cosine) * 2.1f * walk;
                float cheerHop = Mathf.Abs(sine) * 0.2f * celebrateAmount;
                body.localPosition = bodyStart + Vector3.up * (bob + cheerHop) + Vector3.forward * (sine * 0.018f * walk);
                body.localRotation = bodyStartRotation * Quaternion.Euler(-strideLean, windLean, -cosine * 4.4f * walk + sine * 3.5f * celebrateAmount);
                body.localScale = new Vector3(
                    bodyStartScale.x * (1f + 0.008f * stepLift),
                    bodyStartScale.y * (1f + 0.018f * bob),
                    bodyStartScale.z * (1f - 0.006f * stepLift));
            }

            if (head != null)
            {
                head.localPosition = headStart + Vector3.up * bob * 0.55f;
                head.localRotation = headStartRotation * Quaternion.Euler(sine * 2.2f * walk, 0f, cosine * 1.6f * walk);
                head.localScale = headStartScale * (1f + 0.01f * stepLift);
            }

            if (backpack != null)
            {
                backpack.localPosition = backpackStart + new Vector3(-0.015f * Mathf.Abs(cosine) * walk, bob * 0.6f, 0f);
                backpack.localRotation = backpackStartRotation * Quaternion.Euler(cosine * 4f * walk, 0f, sine * 3f * walk);
            }

            AnimateLimb(leftArm, leftArmStart, -30f * celebrateAmount, -28f * sine * walk - (windPulse ? 22f : 0f) - 70f * celebrateAmount);
            AnimateLimb(rightArm, rightArmStart, -30f * celebrateAmount, 28f * sine * walk - (windPulse ? 30f : 0f) + 70f * celebrateAmount);
            AnimateLimb(leftLeg, leftLegStart, 0f, 26f * sine * walk);
            AnimateLimb(rightLeg, rightLegStart, 0f, -26f * sine * walk);

            if (leftShoe != null)
            {
                leftShoe.localRotation = Quaternion.Euler(0f, 0f, -10f * sine * walk);
            }

            if (rightShoe != null)
            {
                rightShoe.localRotation = Quaternion.Euler(0f, 0f, 10f * sine * walk);
            }

            if (hairSpikes != null)
            {
                for (int i = 0; i < hairSpikes.Length; i++)
                {
                    if (hairSpikes[i] == null)
                    {
                        continue;
                    }

                    float flutter = Mathf.Sin(stepTime * 1.3f + i * 0.7f) * (2.5f + 4f * walk);
                    hairSpikes[i].localRotation = Quaternion.Euler(0f, 0f, -24f + i * 8f + flutter);
                }
            }
        }

        static void AnimateLimb(Transform limb, Quaternion start, float xAngle, float zAngle)
        {
            if (limb == null)
            {
                return;
            }

            limb.localRotation = start * Quaternion.Euler(xAngle, 0f, zAngle);
        }
    }
}
