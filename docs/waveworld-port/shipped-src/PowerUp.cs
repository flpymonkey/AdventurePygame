using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
	public Player player;

	public GameObject playerObj;

	public void OnTriggerEnter2D(Collider2D collide)
	{
		Debug.Log("PowerUp Hit");
		playerObj = collide.gameObject;
		Player component = playerObj.GetComponent<Player>();
		Debug.Log(component);
		if (component != null)
		{
			Debug.Log("Player Hit PowerUp");
			player = component;
			alter();
		}
	}

	public abstract void alter();
}
