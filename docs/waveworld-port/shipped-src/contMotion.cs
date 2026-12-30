using UnityEngine;

public class contMotion : MonoBehaviour
{
	private int xVelocity = 10;

	public int levelLength;

	private int yVelocity;

	private void Start()
	{
	}

	private void Update()
	{
		base.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector3(xVelocity, yVelocity);
		if (base.gameObject.transform.position.x > (float)levelLength)
		{
			base.gameObject.GetComponent<Rigidbody2D>().transform.position = new Vector3(-20f, base.gameObject.transform.position.y);
		}
	}
}
