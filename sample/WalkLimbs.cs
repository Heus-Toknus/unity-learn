using UnityEngine;

// 给人是“身体加四肢”拼出来的情况，没有现成走路动画片段时用。
// 挂在角色根物体上。把左臂、右臂、左腿、右腿四个子物体拖进格子。
// 人在按方向键移动时，四肢前后摆；松开键就回到垂下的角度。
//
// 如果角色已经用 Animator 播走路片段，不要再挂这个脚本，
// 两套会抢同一只胳膊，动作会抖。
public class WalkLimbs : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;

    // 摆动幅度，单位是度。太大就像在挥手，太小看不出在走。
    public float swingAngle = 30f;

    // 每秒大约摆几个来回。大一点，步频更快。
    public float stepsPerSecond = 2f;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        bool walking = x * x + z * z > 0.01f;

        // 站着时是 0，四肢放回原位。
        // 走着时这个角度来回变化，所以胳膊会前后甩，而不是转到一个角度停住。
        float swing = 0f;
        if (walking)
        {
            swing = Mathf.Sin(Time.time * stepsPerSecond * Mathf.PI * 2f) * swingAngle;
        }

        // 左右相反，才像走路：左臂向前时右臂向后，腿和同侧的胳膊相反。
        SetSwing(leftArm, swing);
        SetSwing(rightArm, -swing);
        SetSwing(leftLeg, -swing);
        SetSwing(rightLeg, swing);
    }

    void SetSwing(Transform limb, float angle)
    {
        if (limb == null)
        {
            return;
        }

        // 只转这条肢体自己，不改人在世界里的位置。
        // 相对身体转，人转身之后，甩胳膊的方向还是跟着身体。
        // 这一行假定四肢原来的局部旋转是 0，适合方块拼出来的人。
        // 胳膊如果左右扭而不是前后甩，是转轴和模型不一致。
        limb.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}
