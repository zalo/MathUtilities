using System.Collections.Generic;
using UnityEngine;

//-A simple technique for directly manipulating trajectories
//Multiple of these operations can be applied to a trajectory
//in sequence (with different starting/ending points); given an
//arbitrary number of sequentially satisfied constraints
//-Very similar to the concept of the quadratic bezier curve
//-Useful for loop closure and map relinearization (where many 
//spatial collocation constraints need to be directly satisfied).
//https://april.eecs.umich.edu/media/pdfs/olson2006icra.pdf
public class Bezier : MonoBehaviour {
  List<Vector3> deltaPoseHistory = new List<Vector3>();
  Vector3 curFinalPos;
  Vector3 correction;

  public Transform newFinalPos;

	// Use this for initialization
	void Start () {
    //The history starts with the first position, and every entry after that is an offset from the previous one
    deltaPoseHistory.Add(transform.position);
    curFinalPos = transform.position;
	}
	
	// Update is called once per frame
	void Update () {
    Vector3 curDelta = transform.position - curFinalPos;

    if (Vector3.Distance(transform.position, curFinalPos) > 0.1f) {
      deltaPoseHistory.Add(curDelta);
      curFinalPos += curDelta;
    }

    correction = newFinalPos.position - curFinalPos;
  }

  public void OnDrawGizmos() {
    if (deltaPoseHistory.Count > 0) {
      Vector3 curPos = Vector3.zero;
      for (int i = 0; i < deltaPoseHistory.Count; i++) {
        curPos += deltaPoseHistory[i];

        //Blend in the correction from none of it (at the first point) to all of it (at the last point)
        float alpha = (float)i / Mathf.Max(1, deltaPoseHistory.Count - 1);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(curPos + (correction * alpha), 0.1f);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(curPos, 0.1f);
      }
    }
  }
}
