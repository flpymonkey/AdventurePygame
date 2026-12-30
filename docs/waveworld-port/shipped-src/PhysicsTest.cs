using UnityEngine;

public class PhysicsTest : MonoBehaviour
{
	public Rigidbody2D ridged;

	private int timer;

	private bool fellDownlikeAbitch;

	private void Start()
	{
		ridged.rotation = 0f;
		timer = 5;
		fellDownlikeAbitch = false;
	}

	private void Update()
	{
		timer--;
		if (ridged.rotation < -10f)
		{
			ridged.rotation += 3f;
		}
		if (ridged.rotation > 10f)
		{
			ridged.rotation -= 3f;
		}
		if (ridged.rotation < -86f || ridged.rotation > 86f)
		{
			Debug.Log("CRUSHED");
			base.gameObject.GetComponent<Player>().setHealth(base.gameObject.GetComponent<Player>().getHealth() - 1f);
			fellDownlikeAbitch = true;
		}
	}
}
