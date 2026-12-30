using UnityEngine;

public class Coin : PowerUp
{
	private bool started;

	public override void alter()
	{
		player.gainCoin();
		Object.Destroy(GetComponent<Collider2D>());
		Object.Destroy(GetComponent<SpriteRenderer>());
		GetComponent<AudioSource>().Play();
		started = true;
	}

	public void Update()
	{
		if (!GetComponent<AudioSource>().isPlaying && started)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
