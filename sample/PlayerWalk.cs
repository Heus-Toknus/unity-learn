using UnityEngine;

// 挂到角色的根物体上。根物体是 Hierarchy 里代表整个人的那一个，
// 不要挂到胳膊、腿或摄像机上。
//
// 按 WASD 或方向键时，整个人在地面上移动，并转向移动的方向。
// 如果 Inspector 里拖入了 Animator，还会把当前速度交给它。
// 速度参数名叫 Speed。Animator 里用这个数决定播站立还是走路。
// 走路片段在播的时候，骨骼会带动胳膊和腿。
public class PlayerWalk : MonoBehaviour
{
    // Inspector 里改这个数：人每秒大约走多远。数字变大，走得更快。
    public float walkSpeed = 3f;

    // 把同一个角色上的 Animator 组件拖进来。
    // 空着也能走，只是胳膊和腿不会播走路动画。
    public Animator animator;

    void Update()
    {
        // 没有按键时是 0。A/D 或左右方向键改左右，W/S 或上下方向键改前后。
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 高度用 0，移动留在地面上。这段脚本不会把人抬起来。
        Vector3 move = new Vector3(x, 0f, z);

        // 同时按前和左时，两个方向叠在一起会更快。压回同样的速度。
        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        // 挪的是挂着脚本的这个物体，按世界坐标走。
        // W 往场景的蓝色 Z 轴走，不是自动朝摄像机前方走。
        transform.Translate(move * walkSpeed * Time.deltaTime, Space.World);

        // 有输入时才转身。松键后保持最后面对的方向。
        if (move.sqrMagnitude > 0.01f)
        {
            transform.forward = move;
        }

        // 告诉 Animator 现在有多快。0 附近播站立，大于 0 播走路，胳膊腿才跟着片段动。
        // 参数名 Speed 必须和 Animator 窗口里的参数名一致，大小写也要一致。
        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
        }
    }
}
