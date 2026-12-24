using UnityEngine;

public class AccelerationDamping : MonoBehaviour {
  public float dampingRatio = 0.5f;
  Vector3 position, velocity, angularVelocity;
  Quaternion rotation = Quaternion.identity;
  Rigidbody body;
  bool updateHappened = false;

  void Start() {
    body = GetComponent<Rigidbody>();
    position = body.position;
    rotation = body.rotation;
  }

	void FixedUpdate () {
    if (!updateHappened) {
      applyDamping();
    }

    updateHappened = false;
  }
	
	void Update () {
    applyDamping();
    updateHappened = true;
	}


  void applyDamping() {
    body.position = Vector3.Lerp(body.position, position + (Time.fixedDeltaTime * velocity), dampingRatio);
    transform.position = body.position;
    position = body.position;
    body.velocity = Vector3.Lerp(body.velocity, velocity /*+ (Physics.gravity * Mathf.Pow(Time.fixedDeltaTime, 2f) * 2f)*/, dampingRatio);
    velocity = body.velocity;


    //Angular velocity is an axis to spin around, and its length is the speed in radians per second
    Quaternion predictedRotation = Quaternion.AngleAxis(angularVelocity.magnitude * Mathf.Rad2Deg * Time.fixedDeltaTime, angularVelocity) * rotation;
    body.rotation = Quaternion.Slerp(body.rotation, predictedRotation, dampingRatio);
    transform.rotation = body.rotation;
    rotation = body.rotation;
    body.angularVelocity = Vector3.Lerp(body.angularVelocity, angularVelocity, dampingRatio);
    angularVelocity = body.angularVelocity;
  }
}