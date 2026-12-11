using UnityEngine;

public class run_prompt : MonoBehaviour
{
    public GameObject runText;

    public void ShowRunPrompt()
    {
        runText.SetActive(true); 
    }

    public void HideRunPrompt()
    {
        runText.SetActive(false);
    }
}
