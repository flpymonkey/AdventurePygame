using UnityEngine;

public class ignoreCol : MonoBehaviour
{
	public GameObject wave;

	private void Start()
	{
	}

	private void Update()
	{
		Physics2D.IgnoreCollision(base.gameObject.GetComponent<Collider2D>(), wave.GetComponent<Collider2D>());
	}
}
