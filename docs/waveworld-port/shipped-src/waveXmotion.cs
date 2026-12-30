using UnityEngine;

public class waveXmotion : MonoBehaviour
{
	private float totTime;

	public GameObject player;

	public float animSpeed;

	private int xVelocity = 8;

	private int yVelocity;

	private float adjustedYVel;

	private float adjustedXVel;

	private void Start()
	{
		base.gameObject.GetComponent<Animator>().speed = animSpeed;
	}

	private void Update()
	{
		totTime += Time.deltaTime;
		adjustedYVel = 0.5f * ((float)yVelocity + Mathf.Sin(totTime));
		adjustedXVel = 0.2f * ((float)xVelocity + Mathf.Sin(totTime));
		if (!player.GetComponent<Player>().IsShopOpen)
		{
			base.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector3(xVelocity, adjustedYVel);
		}
		else
		{
			base.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector3(0f, 0f);
		}
	}
}
