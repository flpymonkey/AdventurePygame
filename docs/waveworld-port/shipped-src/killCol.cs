using UnityEngine;

public class killCol : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		Debug.Log("Item destroyed!");
		Object.Destroy(collision.gameObject);
	}
}
