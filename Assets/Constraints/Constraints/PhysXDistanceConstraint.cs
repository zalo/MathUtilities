using UnityEngine;
//Keeps two Rigidbodies within a distance of each other by adjusting their velocities
public class PhysXDistanceConstraint : MonoBehaviour {
  Rigidbody body;
  public Rigidbody otherBody;
  public float Dist = 1f;
  void Start() {
    body = GetComponent<Rigidbody>();
  }
  void FixedUpdate() {
    ConstrainRigidbodies(body, otherBody, Dist * Dist);
  }
  void ConstrainRigidbodies(Rigidbody body, Rigidbody otherBody, float sqrDist) {
    Vector3 offset = (otherBody.position + otherBody.velocity * Time.fixedDeltaTime) - (body.position + body.velocity * Time.fixedDeltaTime);
    if ((offset).sqrMagnitude > sqrDist) {
      offset *= sqrDist / (offset.sqrMagnitude + sqrDist) - 0.5f;
      body.velocity -= offset / Time.fixedDeltaTime;
      otherBody.velocity += offset / Time.fixedDeltaTime;
    }
  }
}
