using UnityEngine;

public class JumpPowerUp : PowerUp
{
	private float jumpMultiplier = 1.5f;

	private float maxTime = 5f;

	private float elapsedTime;

	private bool startAltering;

	private float oldJumpForce;

	private void Start()
	{
		GetComponent<Animator>().speed = 0.2f;
	}

	public override void alter()
	{
		Object.Destroy(GetComponent<Collider2D>());
		Object.Destroy(GetComponent<SpriteRenderer>());
		startAltering = true;
		oldJumpForce = player.getJumpForce();
		player.setJumpForce(oldJumpForce * jumpMultiplier);
		GetComponent<AudioSource>().Play();
		playerObj.transform.GetChild(1).GetComponent<SpriteRenderer>().color = Color.magenta;
		playerObj.transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = true;
	}

	private void Update()
	{
		if (startAltering)
		{
			elapsedTime += Time.deltaTime;
		}
		if (elapsedTime >= maxTime)
		{
			player.setJumpForce(oldJumpForce);
			playerObj.transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = false;
			Object.Destroy(base.gameObject);
		}
	}
}
