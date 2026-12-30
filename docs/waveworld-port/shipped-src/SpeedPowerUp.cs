using UnityEngine;

public class SpeedPowerUp : PowerUp
{
	private float speedMultiplier = 1.5f;

	private float maxTime = 5f;

	private float elapsedTime;

	private bool startAltering;

	private float oldSpeed;

	public override void alter()
	{
		Object.Destroy(GetComponent<Collider2D>());
		Object.Destroy(GetComponent<SpriteRenderer>());
		startAltering = true;
		oldSpeed = player.getSpeed();
		player.setSpeed(oldSpeed * speedMultiplier);
		GetComponent<AudioSource>().Play();
		playerObj.transform.GetChild(2).GetComponent<SpriteRenderer>().color = Color.yellow;
		playerObj.transform.GetChild(2).GetComponent<SpriteRenderer>().enabled = true;
	}

	private void Update()
	{
		if (startAltering)
		{
			elapsedTime += Time.deltaTime;
		}
		if (elapsedTime >= maxTime)
		{
			player.setSpeed(oldSpeed);
			playerObj.transform.GetChild(2).GetComponent<SpriteRenderer>().enabled = false;
			Object.Destroy(base.gameObject);
		}
	}
}
