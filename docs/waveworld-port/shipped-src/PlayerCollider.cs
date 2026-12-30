using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
	private void Start()
	{
	}

	public void OnCollisionEnter2D(Collision2D collide)
	{
		Debug.Log("Collided");
		base.transform.parent.gameObject.GetComponent<Player>().setJumping(status: false);
	}
}
