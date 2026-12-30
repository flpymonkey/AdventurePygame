using UnityEngine;

public class ShieldPowerUp : PowerUp
{
	private float maxTime = 5f;

	private float elapsedTime;

	private bool startAltering;

	public override void alter()
	{
		Object.Destroy(GetComponent<Collider2D>());
		Object.Destroy(GetComponent<SpriteRenderer>());
		startAltering = true;
		player.setInvulnerable(invul: true);
		GetComponent<AudioSource>().Play();
		playerObj.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.cyan;
		playerObj.transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = true;
	}

	private void Update()
	{
		if (startAltering)
		{
			elapsedTime += Time.deltaTime;
		}
		if (elapsedTime >= maxTime)
		{
			player.setInvulnerable(invul: false);
			playerObj.transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = false;
			Object.Destroy(base.gameObject);
		}
	}
}
