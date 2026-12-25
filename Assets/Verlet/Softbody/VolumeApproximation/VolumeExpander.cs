using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

//Holds a balloon inside of two capsules, and inflates it until it fills them out.
//(It approximates a shape using just a volume, a surface area, and a way to push points inside of the shape)
[RequireComponent(typeof(MeshFilter))]
public class VolumeExpander : MonoBehaviour {
  [Range(0.1f, 1.5f)]
  public float inflationAmount = 1.0f;
  [Range(1, 10)]
  public int solverIterations = 1;

  protected const bool fastButGarbage = false;
  protected NativeArray<Verlet.DistConstraint> constraints;
  protected Mesh bodyMesh;
  protected Vector3[] originalVerts;
  protected NativeArray<Vector3> bodyVerts;
  protected NativeArray<Vector4> accumulatedDisplacements;
  protected NativeArray<Vector3Int> bodyTriangles;
  protected NativeArray<Vector3> bodyNormals;
  protected Vector4[] kabschVerts;
  protected Vector3[] renderVerts;
  protected Vector3[] renderNormals;
  protected KabschSolver kabschSolver = new KabschSolver();
  protected float initialVolume = (4f / 3f) * Mathf.PI;
  protected float initialSurfaceArea = 4f * Mathf.PI;

  void Start() {
    //Initialize mesh and state variables
    MeshFilter filter = GetComponent<MeshFilter>();
    bodyMesh = Instantiate(filter.mesh);
    bodyMesh.MarkDynamic();
    originalVerts = bodyMesh.vertices;
    renderVerts = bodyMesh.vertices;
    renderNormals = bodyMesh.normals;
    kabschVerts = new Vector4[originalVerts.Length];
    bodyVerts = new NativeArray<Vector3>(originalVerts, Allocator.Persistent);
    bodyNormals = new NativeArray<Vector3>(renderNormals, Allocator.Persistent);
    accumulatedDisplacements = new NativeArray<Vector4>(originalVerts.Length, Allocator.Persistent);
    int[] triangles = bodyMesh.triangles; Vector3Int[] tris = new Vector3Int[triangles.Length / 3];
    for (int i = 0; i < tris.Length; i++) {
      tris[i] = new Vector3Int(triangles[i * 3], triangles[(i * 3) + 1], triangles[(i * 3) + 2]);
    }
    bodyTriangles = new NativeArray<Vector3Int>(tris, Allocator.Persistent);
    filter.mesh = bodyMesh;

    //Create Distance Constraints from Triangles in Mesh
    List<Verlet.DistConstraint> constraintsList = new List<Verlet.DistConstraint>(bodyVerts.Length * 3);
    Verlet.setUpConstraints(bodyMesh, constraintsList, false);
    constraints = new NativeArray<Verlet.DistConstraint>(constraintsList.ToArray(), Allocator.Persistent);

    initialVolume = Verlet.VolumeOfMesh(bodyVerts, bodyTriangles);
  }

  void Update() {
    //Translate the points into world space
    for (int i = 0; i < bodyVerts.Length; i++) {
      bodyVerts[i] = transform.TransformPoint(bodyVerts[i]);
    }

    for (int i = 0; i < solverIterations; i++) {
      //First, ensure that the surface area is what we think it is
      Verlet.resolveDistanceConstraints(constraints, ref bodyVerts, ref accumulatedDisplacements, 1);

      //Next, set the volume of the soft body
      Verlet.setVolume(inflationAmount * initialVolume, bodyVerts, bodyNormals, bodyTriangles, initialSurfaceArea, true, fastButGarbage);
    }

    //Clamp each point to whichever capsule is closer
    for (int j = 0; j < bodyVerts.Length; j++) {
      Vector3 capOne = Constraints.ConstrainToCapsule(bodyVerts[j], Vector3.zero, Vector3.up, 0.25f) - bodyVerts[j];
      Vector3 capTwo = Constraints.ConstrainToCapsule(bodyVerts[j], Vector3.zero, Vector3.right * 1.15f, 0.25f) - bodyVerts[j];
      bodyVerts[j] += (capOne.sqrMagnitude < capTwo.sqrMagnitude) ? capOne : capTwo;
    }

    //Calculate the the position and rotation of the body
    for (int i = 0; i < bodyVerts.Length; i++) { kabschVerts[i] = new Vector4(bodyVerts[i].x, bodyVerts[i].y, bodyVerts[i].z, 1f); }
    Matrix4x4 toWorldSpace = kabschSolver.SolveKabsch(originalVerts, kabschVerts);
    transform.position = toWorldSpace.GetVector3();
    transform.rotation = toWorldSpace.GetQuaternion();

    //Move the points into local space for rendering
    for (int i = 0; i < bodyVerts.Length; i++) {
      bodyVerts[i] = transform.InverseTransformPoint(bodyVerts[i]);
      renderNormals[i] = transform.InverseTransformDirection(bodyNormals[i]);
    }

    //Graphics
    bodyVerts.CopyTo(renderVerts);
    bodyMesh.vertices = renderVerts;
    bodyMesh.normals = renderNormals;
    bodyMesh.RecalculateBounds();
    bodyMesh.UploadMeshData(false);
  }

  void OnDestroy() {
    if (!bodyVerts.IsCreated) { return; }
    bodyVerts.Dispose();
    bodyNormals.Dispose();
    bodyTriangles.Dispose();
    constraints.Dispose();
    accumulatedDisplacements.Dispose();
  }
}
