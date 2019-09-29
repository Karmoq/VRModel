using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using KAR.VRModel.Meshes.Vertices;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveVertex : Tool
	{
		public List<VertexController> controllers = new List<VertexController>();
		public MoveVertexAction currentAction;
		public Collider zone;

		public bool active = false;

		private void OnTriggerEnter(Collider other)
		{
			Debug.Log("Collider Entered");

			if (active) return; // We dont want to change the vertices in the group while the tool is active

			VertexController controller = other.GetComponent<VertexController>();
			if (controller == null) return;
			if (!controllers.Contains(controller))
			{
				controllers.Add(controller);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (active) return; // We dont want to change the vertices in the group while the tool is active

			VertexController controller = other.GetComponent<VertexController>();
			if (controller == null) return;
			if (controllers.Contains(controller))
			{
				controllers.Remove(controller);
			}
		}

		private Vector3 positionLastFrame;
		private void Update()
		{
			if (active)
			{
				foreach (var controller in controllers)
				{
					controller.Move(transform.position - positionLastFrame);
				}
			}
			positionLastFrame = transform.position;
		}

		public override void OnBeginAction()
		{
			// find the mesh we are editing
			active = true;

			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveVertexAction>();
			}

			foreach (var controller in controllers)
			{
				foreach (int index in controller.indices)
				{
					currentAction.prePositions.Add(new VertexPosition(controller.subModel.mesh, index, controller.GetLocalPosition()));
				}
			}
		}

		public override void OnUpdateAction()
		{
		}

		public override void OnCompleteAction()
		{
			active = false;

			foreach (var controller in controllers)
			{
				foreach (int index in controller.indices)
				{
					currentAction.postPositions.Add(new VertexPosition(controller.subModel.mesh, index, controller.GetLocalPosition()));
				}
			}

			if (controllers.Count > 0)
			{
				currentAction.name = "Moved " + controllers.Count + " vertices";
				controllers[0]?.subModel?.model?.history?.mainStream?.AddAction(currentAction);
			}
			Destroy(currentAction);
			currentAction = null;
			controllers.Clear();
		}
	}
}