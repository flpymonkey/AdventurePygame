using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
	public GameObject dBox;

	public Text dText;

	public bool diaglogActive;

	private void Start()
	{
	}

	private void Update()
	{
		if (diaglogActive && Input.GetKeyDown(KeyCode.Space))
		{
			dBox.SetActive(value: false);
			diaglogActive = false;
		}
	}

	public void showBox(string dialogue)
	{
		diaglogActive = true;
		dBox.SetActive(value: true);
		dText.text = dialogue;
	}
}
