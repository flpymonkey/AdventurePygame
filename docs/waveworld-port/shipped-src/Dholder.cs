using UnityEngine;

public class Dholder : MonoBehaviour
{
	public string dialogue;

	private DialogManager dMan;

	private void Start()
	{
		dMan = Object.FindObjectOfType<DialogManager>();
	}

	private void Update()
	{
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (other.gameObject.name == "player")
		{
			dMan.showBox(dialogue);
		}
	}
}
