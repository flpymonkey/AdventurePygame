using UnityEngine;

public class ShopOptionScript : MonoBehaviour
{
	public enum ShopOptionTypes
	{
		EXIT,
		JUMPS,
		HEALTH,
		SPEED
	}

	public int type;

	public bool moving;

	public int timesBought;

	public int maxPurchases = 4;

	public Sprite[] stateImages = new Sprite[10];

	private float startY;

	private float totalTime;

	private float wiggleHeight;

	private float wiggleSpeed;

	private void Start()
	{
		startY = base.gameObject.transform.localPosition.y;
		wiggleHeight = base.gameObject.transform.parent.GetComponent<ShopScript>().wiggleHeight;
		wiggleSpeed = base.gameObject.transform.parent.GetComponent<ShopScript>().wiggleSpeed;
	}

	private void Update()
	{
		if (moving)
		{
			base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, startY + Mathf.Sin(totalTime * wiggleSpeed) * wiggleHeight);
			totalTime += Time.deltaTime;
		}
		else
		{
			totalTime = 0f;
		}
		base.gameObject.GetComponent<SpriteRenderer>().sprite = stateImages[Mathf.Min(timesBought, stateImages.Length - 1)];
	}
}
