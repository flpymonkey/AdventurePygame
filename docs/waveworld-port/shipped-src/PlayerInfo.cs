using UnityEngine;

public class PlayerInfo
{
	public static int[] purchases = new int[4];

	public static int coins;

	public static void Restore(Player ps)
	{
		ps.MaxHealth *= Mathf.Pow(1.25f, purchases[2]);
		ps.setJumpForce(ps.getJumpForce() * Mathf.Pow(1.25f, purchases[1]));
		ps.setSpeed(ps.getSpeed() * Mathf.Pow(1.25f, purchases[3]));
		ps.Coins = coins;
	}

	public static void RestoreStore(ShopScript ss)
	{
		for (int i = 0; i < purchases.Length; i++)
		{
			ss.gameObject.transform.GetChild(i).GetComponent<ShopOptionScript>().timesBought = purchases[i];
		}
	}
}
