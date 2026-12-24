MathUtilities
=====================

A grab bag of some of the neat math and physics tricks that I've amassed over the last few years, implemented in Unity's C#.  You're free to use the code here however you like, except for the parts that carry their own license; most notably, the [Linear Assignment](#linear-assignment) solver is for **non-commercial use only**.

## [Generalized Mesh Deformation](https://github.com/zalo/MathUtilities/tree/master/Assets/Deform)
<img src="https://i.imgur.com/8qb8s5t.gif">

An extremely fast, general mesh-deformation algorithm with arbitrary point-placement and configurable rigidity.  Has the desirable property that it acts like a rigid Kabsch when the "weight" (ductility) is set to 0, but smoothly blends in deformation as the weight is increased.

The implementation is similar to Linear Blend Skinning, but the skinning weights are automatically calculated with [Inverse Distance Weighting](https://en.wikipedia.org/wiki/Inverse_distance_weighting) (in cartesian _or_ surface space), and the "bone rotations" are calculated to optimally preserve the angular relationships between the control points.


## [Signed Distance Field Texture Rendering](https://github.com/zalo/MathUtilities/tree/master/Assets/Volume)
<img src="https://i.imgur.com/k7J0I7k.gif">

A simple example for raymarching and painting/blitting-to volumetric distance field textures.  Distance Fields are regions of space that store the distance to the nearest surface at each point in space.  This property allows them to represent and render solid shapes of arbitrary geometry and topology.

This particular implementation also stores the normalized vector toward the nearest point (the normal or gradient of the field).  This is useful for physics queries and lighting (without taking the numerical derivative).


## [Kabsch](https://github.com/zalo/MathUtilities/blob/master/Assets/Kabsch/Kabsch.cs)
<img src="http://i.imgur.com/2qhRmtN.gif">

Also known as Procrustes Analysis, this algorithm can take in an arbitrary set of point-pairs and find the globally optimal rigid translation and rotation to minimize the distance between those point pairs.  Incredibly useful, and very cheap.   Uses Matthias Muller's polar decomposition solver in place of SVD, as outlined here: https://animation.rwth-aachen.de/media/papers/2016-MIG-StableRotation.pdf

Update: Added an example for averaging arbitrary numbers of quaternions.  Unlike a normalized lerp (averaging the quaternion components in linear space and then normalizing), it isn't affected by quaternions with opposite signs that represent the same rotation.


## [Least Squares Line/Plane Fitting](https://github.com/zalo/MathUtilities/blob/master/Assets/LeastSquares/LeastSquaresFitting.cs#L37) [[Pic]](https://i.imgur.com/xTGKnx5)
<img src="https://i.imgur.com/NBtYiIq.gif">

A generic helper utility for fitting lines and planes to point-sets in 3D.  Uses a matrix-less formulation* to solve for the orthogonal lines and planes of best fit; it works in any orientation and is extensible to arbitrary dimensionality.

*(this is equivalent to using [Power Iteration](https://en.wikipedia.org/wiki/Power_iteration) to find the largest eigenvector of the points' covariance matrix, but without building the matrix.  It avoids the usual SVD, which may be unnecessarily expensive for just the line/plane of best fit)

## [Stereographic/Fisheye Camera](https://github.com/zalo/MathUtilities/tree/master/Assets/StereographicCamera) [[Wiki]](https://en.wikipedia.org/wiki/Stereographic_projection)
<img src="http://i.imgur.com/MO6RLZq.gif">

A prefab that concatenates and warps the images from four cameras into one 180 degree fisheye view, projected stereographically.


## [Verlet Softbody, Rigidbody, and Chain](https://github.com/zalo/MathUtilities/tree/master/Assets/Verlet)
<img src="http://i.imgur.com/y1jYAzw.gif"> <img src="http://i.imgur.com/xlAhkL4.gif">

Numerous examples of using verlet integration ([a subset of Position Based Dynamics](http://matthias-mueller-fischer.ch/publications/posBasedDyn.pdf)) to simulate soft/rigid bodies, cloth, and particle linkage chains.


## [Kalman Filter](https://github.com/zalo/MathUtilities/blob/master/Assets/Kalman/KalmanFilter.cs) [[Wiki]](https://en.wikipedia.org/wiki/Kalman_filter#Details)
<img src="http://i.imgur.com/SL5JJMv.gif">

A textbook implementation of a Kalman filter (transcribed from wikipedia)   Kalman filters are a form of bayesian filtering; they are capable of taking in information from multiple sources and "fusing" them into a signal that is cleaner/more accurate than any of the constituent signals.  A properly tuned Kalman filter is the mathematically "optimal" technique for turning noisy data into clean data in real time (as long as the noise follows a gaussian distribution and the data varies linearly).  In practice one must deal with biases and non-linearly varying quantities.


## [Constraints](https://github.com/zalo/MathUtilities/tree/master/Assets/Constraints)/[Inverse Kinematics](https://github.com/zalo/MathUtilities/blob/master/Assets/IK/CCDIK/CCDIKJoint.cs)
<img src="http://i.imgur.com/uymJf1L.gif"> <img src="http://i.imgur.com/ov58hQH.gif">

A set of constraint functions that can be used to build [an iterative inverse kinematics solver.](https://makeshifted.itch.io/dexter-arm-ik)

[Nice introductory Tutorial to the concept behind CCDIK and the Kinematic Jacobian](http://www.elysium-labs.com/robotics-corner/learn-robotics/introduction-to-robotics/kinematic-jacobian/)


### Inverse-Kinematics: [CCDIK Illustration](https://github.com/zalo/MathUtilities/tree/master/Assets/IK/Tutorials/CCDIK) vs [FABRIK Illustration](https://github.com/zalo/MathUtilities/tree/master/Assets/IK/Tutorials/FABRIK)
<img src="https://i.imgur.com/x2AkTX2.gif"> <img src="https://i.imgur.com/kPwSHU0.gif">


### [Robotic Configuration Space Visualization](https://github.com/zalo/MathUtilities/tree/master/Assets/IK/CCDIK/Configuration) [[Pic]](https://i.imgur.com/kHdEZto.png) and [Collision-Aware IK](https://github.com/zalo/MathUtilities/blob/master/Assets/IK/CCDIK/Collision/CCCDIK.cs) [[Gif]](https://i.imgur.com/2BGw3vt.gif)
The "Configuration Space" can be visualized by graphing the penetration of a robot with it's environment (and itself) as a distance field, where each axis is the angle/configuration of an individual joint.  By path finding through valid regions in this space, one is actually planning the motion of the robot from one configuration to another.   The gradient of the configuration space can also be used for light depenetration of the robot from invalid configurations.
However, because precomputing the configuration space is slow (and must be redone for objects in the environment), I developed a variant of CCDIK (CCCDIK :) ) which iteratively depenetrates itself from the environment by temporarily treating the contact point as a new end-effector.


## Other experiments:


### [Nelder-Mead (Amoeba) Numerical Optimizer](https://github.com/zalo/MathUtilities/blob/master/Assets/Amoeba/NelderMead.cs) [[Wiki]](https://en.wikipedia.org/wiki/Nelder-Mead_method)
<img src="https://i.imgur.com/IBsFoMd.gif">

A general, n-dimensional implementation of Nelder and Mead's gradient-less numerical optimization method for minimizing cost functions.  This is a popular optimization technique for problems with high-dimensionality and no gradient information.  Included is an example of optimizing a 5-DoF IK system (far less efficient than CCDIK, but more flexible overall).  Also contains a numerical gradient descent optimizer for comparison.


### [Linear Assignment](https://github.com/zalo/MathUtilities/tree/master/Assets/Assignment)
A port of Roy Jonker's famous solution to the [Linear Assignment Problem](https://en.wikipedia.org/wiki/Assignment_problem).  Allows you to take two arbitrary lists of objects (with a cost to pair objects in each of them to each other), and to find the globally optimal pairing betweeing objects in these lists.  Extremely handy.

**This solver is licensed for non-commercial use only**, unlike the rest of this repository.  See the top of the source file for commercial licensing details.

### [Spatial Hashing](https://github.com/zalo/MathUtilities/blob/master/Assets/SpatialHashing/SpatialHashing.cs)
A reimplementation of [Matthias Muller Fischer's O(1) Spatial Hashing system](https://www.youtube.com/watch?v=D2M8jTtKi44) for Particle-Particle collision lookups.  Generally results in a >20x speedup over naive O(n^2) collision checking.

### [Linear Blend Skinning](https://github.com/zalo/MathUtilities/blob/master/Assets/Skinning/LinearBlendSkinning.cs)
A reference implementation that demonstrates how to apply bone motions to a model using the data contained within a skinned mesh renderer.   As they say, there is more than one way to skin a mesh.


### [Per-Pixel Texture Reprojection](https://github.com/zalo/MathUtilities/tree/master/Assets/Projection)
Demonstrates how to set up a shader to project a texture onto scene geometry using a (disabled) camera as the projector frustum.  Useful for [illusions](https://github.com/zalo/MathUtilities/tree/master/Assets/Projection/Illusion).


### [Quasirandom Point Generation](https://github.com/zalo/MathUtilities/blob/master/Assets/Quasirandom/QuasirandomSequence.cs#L16)
<img src="https://i.imgur.com/jdq4Qrb.gif">

Contains a class for generating a near-uniform quasirandom distribution of points for arbitrary dimensionality and point counts.
Based off of the article here: http://extremelearning.com.au/unreasonable-effectiveness-of-quasirandom-sequences/


### [Distance Field Particle Displacement](https://github.com/zalo/MathUtilities/blob/master/Assets/VectorField/ParticleDistanceField.cs#L10) [[Gif]](https://imgur.com/0kWoSfJ)
Shows an interesting technique for displacing particles to flow around distance fields (would work very well in UE4's Niagara).


### [Minkowski Difference Visualizer](https://github.com/zalo/MathUtilities/tree/master/Assets/Minkowski)
<img src="https://i.imgur.com/ZmAT3Sm.gif">

Uses a compute shader to draw arbitrary 2D Minkowski "Differences" in real time.  The Minkowski Sum (and its modification, the "Minkowski Difference") is a core operation in collision detection.  This concept allows for a fully generalized way of determining whether any two objects are intersecting, and what the minimum translation is that separates them.  The key is determining whether the origin (of the coordinate system used in the operation) is inside of the resulting Minkowski Difference shape.   GJK is a collision detection technique that implements this check quickly for convex objects, with only a few samples of the implicit Minkowski Difference.


### [Bidirectional Raycasting](https://github.com/zalo/MathUtilities/tree/master/Assets/Raycast)
<img src="https://i.imgur.com/uTcYYPF.gif">

Operates like a standard raycast, but returns both entry and exit information.  Useful for building wires that wrap around the environment and bullet entry/exit effects.


### [Bang-Bang Kinetic Time-Optimal Movement Controller](https://github.com/zalo/MathUtilities/tree/master/Assets/Control) [[Gif]](https://i.imgur.com/ptwHgew.gif)
A special heuristic formula to compute the time-optimal movement trajectory for a double-integrating mass with limited thrust.

Formula taken from this excellent course: http://underactuated.csail.mit.edu/underactuated.html?chapter=9


### [Bézier Trajectory Deformation](https://github.com/zalo/MathUtilities/tree/master/Assets/Bezier)
<img src="https://i.imgur.com/Tm3a9by.gif">

This is a technique for augmenting the end-point of trajectories composed of discrete segments, using a rigid-as-possible/"Blossoming" (Bézier-like) interpolation scheme.  Includes an implementation for both 3D and 6D trajectories.

Inspired by this paper: https://april.eecs.umich.edu/media/pdfs/olson2006icra.pdf


### [Rigid Transform Pivot Point](https://github.com/zalo/MathUtilities/tree/master/Assets/Pivot) [[Gif]](https://imgur.com/5iCUe2A)
What appears to be a unique geometric solution for calculating the pivot point of a rigid transformation in 2D and 3D (where applicable).  Is computationally efficient, geometrically intuitive, and can be extended to arbitrary dimensions.


### [Weighted Average Smoothing Spline](https://github.com/zalo/MathUtilities/tree/master/Assets/WeightedAverage) [[Gif]](https://i.imgur.com/NgNkZJ2.gif)

An example demonstrating how using a sliding window weighted average can yield a continuous smoothing spline for noisy 6 DoF data.


### [Thick Tesellated Plane Generator](https://github.com/zalo/MathUtilities/tree/master/Assets/ThickPlane)
Useful for generating solid meshes that are essentially deformed planes (shapes that are common in free-form optics).


### [Capsule Mesh Generator](https://github.com/zalo/MathUtilities/tree/master/Assets/Capsule) [[Shadertoy]](https://www.shadertoy.com/view/4l2cRW)
Useful for generating capsule meshes with an arbitrary length and radius.


### [Raytraced Sphere](https://github.com/zalo/MathUtilities/tree/master/Assets/Sphere)
A little shader that raytraces a pixel-perfect sphere on your object/billboard, for when you want to be pixel-bound rather than vertex bound...

Also contains a small demo for finding tangential points to circles and spheres.


### [Runtime .json GameObject Serialization](https://github.com/zalo/MathUtilities/blob/master/Assets/Serialization/SerializedGameObject.cs)
A serialization utility that smartly serializes and deserializes game object hierarchies, engine components, monobehaviours, references, and more at runtime using reflection.   Useful for a save/load system or a runtime editor.


### [Matrix Class](https://github.com/zalo/MathUtilities/blob/master/Assets/Kalman/Matrix.cs)
A generic matrix class and a set of basic matrix operations (multiplication, addition, subtraction, inversion, cholesky decomposition, and more).  Written to support the implementation of the Kalman Filter.   Usage of any of these operations will allocate a new array (garbage), so be careful about using this on performance constrained systems.


### [Haptic Probe](https://github.com/zalo/MathUtilities/tree/master/Assets/Probe) [[Gif]](http://i.imgur.com/Ljy3U8y.gif)

An example implementing a haptic probe, where the force on the effector of the haptic controller is equal to the linear and angular displacement of the green cube to the gray one.


### [Bundle Adjustment](https://github.com/zalo/MathUtilities/tree/master/Assets/BundleAdjustment) [[Gif]](https://i.imgur.com/rRBd6g9.gif)

My attempts at implementing [Bundle Adjustment](https://en.wikipedia.org/wiki/Bundle_adjustment) (an algorithm which attempts to solve for the relative motion between two camera images, given the motion of a set of feature-points between the images). The stereo-case now converges to a unique 6-DoF pose (in most situations).  With only two cameras, the distance between them must be known in advance.  This implementation is highly parallelizable.


### [Torque Extension for HingeJoints](https://github.com/zalo/MathUtilities/tree/master/Assets/Torque)
This adds a function to apply torque "through" HingeJoints and to Rigidbodies in general.


### [n-Torus Encoding](https://github.com/zalo/MathUtilities/blob/master/Assets/Torus/Torus.cs#L21)
An untested function for encoding an n-dimensional vector to the surface of an n+1 dimensional torus.  Originally intended to allow Neural Networks to learn continuous cyclic functions without ballooning the dimensionality to 2n (ie trivial x -> (sin(x), cos(x)) case).


### [Acceleration Dampened Rigidbodies](https://github.com/zalo/MathUtilities/tree/master/Assets/AccelerationDamping)
Attempts to simulate soft-spongy contact by damping the accelerations that are be applied to an object.  Phenomena like friction cause it to exhibit strange artifacts...


### [2D Platforming Character](https://github.com/zalo/MathUtilities/tree/master/Assets/Platformer)
<img src="http://i.imgur.com/wIeKqxp.gif">

Uses a neat trick where, if the anchor of a spring joint is moved, both connected rigidbodies are physically affected. This allows one to easily simulate "muscles".


### [Automatic Differentiation](https://github.com/zalo/MathUtilities/tree/master/Assets/Automatic%20Differentiation) [[Wiki]](https://en.wikipedia.org/wiki/Automatic_differentiation#Automatic_differentiation_using_dual_numbers)
Calculates the exact derivatives of functions by evaluating them with dual numbers (numbers which carry their derivative around with them).  Includes examples that use these derivatives for curve fitting, transform fitting, and inverse kinematics.  Has its own (MIT) license.


### [Binary Space Partition](https://github.com/zalo/MathUtilities/tree/master/Assets/BSP) and [Bounding Sphere](https://github.com/zalo/MathUtilities/tree/master/Assets/BSH)
A binary tree of splitting planes for quickly finding the closest point on a mesh, and Ritter's algorithm for finding an approximate bounding sphere around a set of points.


### [Convex Hull](https://github.com/zalo/MathUtilities/tree/master/Assets/ConvexHull)
Builds a convex hull around a set of points by adding them one at a time.  There is a version using Unity's Job System, and a [simplified version](https://github.com/zalo/MathUtilities/blob/master/Assets/ConvexHull/SimplifiedConvexHullImplementation.cs) that's easier to learn from.


### [Convex Intersection](https://github.com/zalo/MathUtilities/tree/master/Assets/Intersection) [[Wiki]](https://en.wikipedia.org/wiki/Dykstra%27s_projection_algorithm)
Finds a point that is inside of two convex colliders by repeatedly projecting onto each of them.  Compares three variations of this idea.


### [Biquadratic Interpolation](https://github.com/zalo/MathUtilities/tree/master/Assets/BiquadraticInterpolation)
Smoothly warps a grid using a 3x3 set of control points.  Based on [this article](https://wordsandbuttons.online/biwhatever_transformations.html).


### [Spherical Triangles](https://github.com/zalo/MathUtilities/tree/master/Assets/SphericalTriangles) [[Wiki]](https://en.wikipedia.org/wiki/Spherical_trigonometry#Area_and_spherical_excess)
Calculates the solid angle of a triangle (how much of your view it takes up) from the interior angles of its projection onto a sphere.


### [Ellipsoidal Mirrors](https://github.com/zalo/MathUtilities/tree/master/Assets/Ellipsoid)
Constructs ellipsoids from their two focal points, and raytraces the reflections in a system of ellipsoidal and planar mirrors.


### [Distortion Inversion](https://github.com/zalo/MathUtilities/tree/master/Assets/DistortionInversion)
Bakes the inverse of an arbitrary UV distortion function to a texture by rendering a distorted mesh.


### [Autostereoscopic Display](https://github.com/zalo/MathUtilities/tree/master/Assets/Autostereo)
Simulates a glasses-free 3D display, which uses a parallax barrier to show a different image to each eye.


### [Additive Motion Blur](https://github.com/zalo/MathUtilities/tree/master/Assets/MotionBlur)
Blurs a moving object by drawing many instances of it along its path.


### [Lightning](https://github.com/zalo/MathUtilities/tree/master/Assets/Lightning)
Draws lightning bolts between two points by bending random walks towards their destination.


### [Navigation Mesh Unrolling](https://github.com/zalo/MathUtilities/tree/master/Assets/Pathfinding)
Rearranges the vertices of a navigation mesh until the straight-line distances between them match their walking distances.


### [Piercing](https://github.com/zalo/MathUtilities/tree/master/Assets/Pierce)
Lets sharp objects stab into other rigidbodies (and be pulled back out) using configurable joints.


### [Reorderable List](https://github.com/zalo/MathUtilities/tree/master/Assets/Reorderable)
A list of objects in the scene that can be reordered by dragging them.


### [Rolling Cubes](https://github.com/zalo/MathUtilities/tree/master/Assets/Rolling)
<img src="http://i.imgur.com/T3p8EpK.gif">

Fun for the whole family!
