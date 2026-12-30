using UnityEngine;

public class WaveMotion : MonoBehaviour
{
	public GameObject[] controls = new GameObject[5];

	private float goalHeight;

	private void Start()
	{
		Rigidbody2D component = base.gameObject.GetComponent<Rigidbody2D>();
		component.gravityScale = 0f;
		component.mass = 100f;
		component.bodyType = RigidbodyType2D.Kinematic;
		component.constraints = RigidbodyConstraints2D.FreezePositionX;
		component.freezeRotation = true;
	}

	private void Update()
	{
		goalHeight = 0f;
		for (int i = 0; i < controls.Length; i++)
		{
			if (controls[i] != null)
			{
				float num = controls[i].GetComponent<WaveControlScript>().waveHeight;
				int waveWidth = controls[i].GetComponent<WaveControlScript>().waveWidth;
				goalHeight += num / (1f + Mathf.Pow(base.gameObject.transform.position.x - controls[i].GetComponent<WaveControlScript>().transform.position.x, 2f) / (float)waveWidth);
			}
		}
		float y = (goalHeight - base.gameObject.transform.position.y + controls[0].GetComponent<WaveControlScript>().baseHeight) * (float)controls[0].GetComponent<WaveControlScript>().velocity;
		base.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(0f, y);
	}
}
