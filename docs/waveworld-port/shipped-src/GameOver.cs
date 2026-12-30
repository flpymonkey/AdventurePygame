using UnityEngine;

public class GameOver : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Player")
		{
			Debug.Log("THE SHOP IS OPEN BABBYYYYYYYY");
			collision.gameObject.GetComponent<Player>().IsShopOpen = true;
		}
	}
}
