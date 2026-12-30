using UnityEngine;

public class cameraMotion : MonoBehaviour
{
	public float origY;

	public GameObject player;

	private float height;

	private float width;

	private void Start()
	{
		height = 2f * Camera.main.orthographicSize;
		width = height * Camera.main.aspect;
	}

	private void LateUpdate()
	{
		Camera.main.GetComponent<Transform>().position = new Vector3(player.transform.position.x + width / 4f, player.transform.position.y + 2f, -10f);
	}
}
