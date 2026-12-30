using UnityEngine;

public class activateWhenRender : MonoBehaviour
{
	public int eventualMass = 1;

	private void Start()
	{
	}

	private void Update()
	{
		if (base.gameObject.GetComponent<Renderer>().isVisible)
		{
			Debug.Log("in frame");
			base.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
			base.gameObject.GetComponent<Rigidbody2D>().mass = eventualMass;
		}
	}
}
