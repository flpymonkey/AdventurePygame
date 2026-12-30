using UnityEngine;

public class ButtonController : MonoBehaviour
{
	public void ChangeScene(string sceneName)
	{
		Application.LoadLevel(sceneName);
	}
}
