using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopScript : MonoBehaviour
{
	public GameObject player;

	public AudioSource buy;

	public AudioSource noBuy;

	public GameObject exitOption;

	public GameObject[] shopOptions = new GameObject[3];

	public float wiggleHeight = 5f;

	public float wiggleSpeed = 3f;

	private Player playerScript;

	public KeyCode left;

	public KeyCode right;

	public KeyCode up;

	public KeyCode down;

	private bool exit;

	private int position;

	public AudioSource scream;

	private bool screamed;

	private void Start()
	{
		playerScript = player.GetComponent<Player>();
		left = playerScript.left;
		right = playerScript.right;
		up = playerScript.up;
		down = playerScript.down;
		PlayerInfo.RestoreStore(this);
	}

	private void Update()
	{
		exitOption.GetComponent<SpriteRenderer>().enabled = playerScript.IsShopOpen;
		GameObject[] array = shopOptions;
		foreach (GameObject gameObject in array)
		{
			gameObject.GetComponent<SpriteRenderer>().enabled = playerScript.IsShopOpen;
		}
		if (!playerScript.IsShopOpen)
		{
			return;
		}
		if (!screamed)
		{
			scream.Play();
			screamed = true;
		}
		GameObject[] array2 = shopOptions;
		foreach (GameObject gameObject2 in array2)
		{
			gameObject2.GetComponent<ShopOptionScript>().moving = false;
		}
		exitOption.GetComponent<ShopOptionScript>().moving = false;
		if (Input.GetKeyDown(left))
		{
			position--;
			if (position < 0)
			{
				position = shopOptions.Length - 1;
			}
			exit = false;
		}
		else if (Input.GetKeyDown(right))
		{
			position++;
			if (position >= shopOptions.Length)
			{
				position = 0;
			}
			exit = false;
		}
		else if (Input.GetKeyUp(down))
		{
			exit = true;
		}
		if (!exit)
		{
			shopOptions[position].GetComponent<ShopOptionScript>().moving = true;
		}
		else
		{
			exitOption.GetComponent<ShopOptionScript>().moving = true;
		}
		if (!Input.GetKeyDown(up))
		{
			return;
		}
		int num = ((!exit) ? shopOptions[position].GetComponent<ShopOptionScript>().type : exitOption.GetComponent<ShopOptionScript>().type);
		int num2 = 10 * (int)Mathf.Pow(2f, shopOptions[position].GetComponent<ShopOptionScript>().timesBought);
		switch (num)
		{
		case 0:
			PlayerInfo.purchases = GetPurchases();
			PlayerInfo.coins = playerScript.Coins;
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			break;
		case 2:
			if (playerScript.Coins >= num2 && shopOptions[position].GetComponent<ShopOptionScript>().timesBought < shopOptions[position].GetComponent<ShopOptionScript>().maxPurchases)
			{
				playerScript.MaxHealth *= 1.25f;
				playerScript.Coins -= num2;
				shopOptions[position].GetComponent<ShopOptionScript>().timesBought++;
				buy.Play(0uL);
			}
			else
			{
				noBuy.Play(0uL);
			}
			break;
		case 1:
			if (playerScript.Coins >= num2 && shopOptions[position].GetComponent<ShopOptionScript>().timesBought < shopOptions[position].GetComponent<ShopOptionScript>().maxPurchases)
			{
				playerScript.setJumpForce(playerScript.getJumpForce() * 1.25f);
				playerScript.Coins -= num2;
				shopOptions[position].GetComponent<ShopOptionScript>().timesBought++;
				buy.Play(0uL);
			}
			else
			{
				noBuy.Play(0uL);
			}
			break;
		case 3:
			if (playerScript.Coins >= num2 && shopOptions[position].GetComponent<ShopOptionScript>().timesBought < shopOptions[position].GetComponent<ShopOptionScript>().maxPurchases)
			{
				playerScript.setSpeed(playerScript.getSpeed() * 1.25f);
				playerScript.Coins -= num2;
				shopOptions[position].GetComponent<ShopOptionScript>().timesBought++;
				buy.Play(0uL);
			}
			else
			{
				noBuy.Play(0uL);
			}
			break;
		}
	}

	public int[] GetPurchases()
	{
		int[] array = new int[base.gameObject.transform.childCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = base.gameObject.transform.GetChild(i).GetComponent<ShopOptionScript>().timesBought;
		}
		return array;
	}
}
