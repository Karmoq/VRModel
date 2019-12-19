using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class ToolHandleFalloff : ToolHandleBehaviour
	{
		public ToolHandleShape shape;

		public AnimationCurve fallOffCurve;
		public bool updateFallOffWhileMoving = false;

		private void Awake()
		{
			if (shape == null) shape = GetComponent<ToolHandleShape>();
		}

		public float GetFallOffValue(Vector3 position, Vector3 origin, int rigidbodyIndex, float maxRange)
		{
			float xValue = GetFallOffXPosition(position, origin, rigidbodyIndex, maxRange);

			float result = fallOffCurve.Evaluate(xValue);
			return result;
		}

		/// <summary> Gets the x position of the falloff curve by calculating the distance from origin to the position and checking how far out it is </summary> // TODO: Explain this better
		private float GetFallOffXPosition(Vector3 position, Vector3 origin, int rigidbodyIndex, float maxRange)
		{
			// Cast a ray to get the max distance from the center to the collider that goes through the point
			// Get the ratio of the distances and use it to get the falloff Value
			Vector3 target = (position - origin).normalized * maxRange * 2;
			float distance = Vector3.Distance(position, origin);
			debugVectors.Add(target);

			// Create a ray that cast from outside towards the center of the collider, since the ray would return the center if it was cast from inside out.
			RaycastInput raycastInput = new RaycastInput()
			{
				Start = target,
				End = origin,
				Filter = ToolHandleShape.Filter
			};

			var physicsWorldSystem = World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;

			Unity.Physics.RaycastHit hitInfo;
			collisionWorld.CastRay(raycastInput, out hitInfo);

			var hitDistance = Vector3.Distance(hitInfo.Position, origin);

			if (hitDistance != 0)
			{
				return 1 - (distance / hitDistance);
			}
			else
			{
				return 1;
			}
		}

		public List<Vector3> debugVectors = new List<Vector3>();
		public List<Vector3> debugPoints = new List<Vector3>();
		public Vector3 debugVector;

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			foreach (var vector in debugVectors)
			{
				Gizmos.DrawLine(debugVector, debugVector + vector);
			}
			Gizmos.color = Color.red;
			foreach (var point in debugPoints)
			{
				Gizmos.DrawSphere(point, 0.01f);
			}

			debugPoints.Clear();
			debugVectors.Clear();
			debugVector = transform.position;
		}
	}
}