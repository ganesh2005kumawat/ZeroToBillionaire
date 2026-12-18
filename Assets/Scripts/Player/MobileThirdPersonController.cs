using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class MobileThirdPersonController : MonoBehaviour
{
    public Transform cameraPivot;
    public float moveSpeed = 4.2f, rotationSpeed = 12f, gravity = -18f;
    CharacterController cc; Vector2 input; float vertical, yaw;
    void Awake() { cc = GetComponent<CharacterController>(); }
    public void SetMoveInput(Vector2 v) { input = Vector2.ClampMagnitude(v, 1); }
    public void SetCameraDrag(Vector2 d) { yaw += d.x * .12f; if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(12, yaw, 0); }
    void Update() {
#if UNITY_EDITOR || UNITY_STANDALONE
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetMouseButton(1)) SetCameraDrag(new Vector2(Input.GetAxis("Mouse X") * 15, 0));
#endif
        Vector3 f = cameraPivot ? cameraPivot.forward : transform.forward; f.y = 0; f.Normalize();
        Vector3 r = cameraPivot ? cameraPivot.right : transform.right; r.y = 0; r.Normalize();
        Vector3 dir = f * input.y + r * input.x; if (dir.sqrMagnitude > 1) dir.Normalize();
        if (dir.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), rotationSpeed * Time.deltaTime);
        if (cc.isGrounded && vertical < 0) vertical = -2; vertical += gravity * Time.deltaTime;
        Vector3 velocity = dir * moveSpeed; velocity.y = vertical; cc.Move(velocity * Time.deltaTime);
    }
}
