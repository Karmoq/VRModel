using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	public class LoadModelToolHandle : ToolHandle<LoadModelTool>
	{
		public List<MeshRenderer> renderers = new List<MeshRenderer>();
		public Material highlightMaterial;
		public LineRenderer rayRenderer;

		private void Start()
		{
			LoadRenderers();
			highlightMaterial = Resources.Load<Material>("Outline");
		}

		protected override void BeginAction()
		{
			if (currentRenderer != null)
			{
				SceneModeController.singleton.LoadModel(currentRenderer);
			}
		}

		protected override void EndAction()
		{
		}
		private MeshRenderer currentRenderer;

		protected override void Update()
		{
			currentRenderer = CastRayAtRenderers();
			if (currentRenderer != null)
			{
				HighlightRenderer(currentRenderer);
			}
		}

		private void LoadRenderers()
		{
			renderers.Clear();
			foreach (var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
			{
				if (root == transform.root)
				{
					Debug.Log(transform.root);
					continue;
				}
				foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
				{
					renderers.Add(renderer);
				}
			}
		}

		private MeshRenderer CastRayAtRenderers()
		{
			Ray ray = new Ray(transform.position, transform.forward);
			MeshRenderer result = null;
			float distance = transform.lossyScale.x * 10;
			for (int i = renderers.Count - 1; i >= 0; i--)
			{
				if (renderers[i] == null) renderers.Remove(renderers[i]);
			}
			foreach (var renderer in renderers)
			{
				if (renderer.transform.root == transform.root) continue;
				float dist = 0;
				if (renderer.bounds.IntersectRay(ray, out dist))
				{
					if (dist < distance)
					{
						result = renderer;
						distance = dist;
					}
				}
			}
			rayRenderer.SetPosition(0, transform.position);
			rayRenderer.SetPosition(1, transform.position + (transform.forward * distance));
			if (transform.lossyScale.x != 0)
			{
				float width = 1 / transform.lossyScale.x;
				rayRenderer.startWidth = rayRenderer.endWidth = width;
			}
			return result;
		}

		private void HighlightRenderer(MeshRenderer renderer)
		{
			Mesh mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
			Matrix4x4 matrix = Matrix4x4.TRS(renderer.transform.position, renderer.transform.rotation, renderer.transform.lossyScale);
			Graphics.DrawMesh(mesh, matrix, highlightMaterial, 0);
		}
	}
}