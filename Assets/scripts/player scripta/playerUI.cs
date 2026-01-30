using UnityEngine;
using TMPro;

public class playerUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI prompttext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void updatetext(string promptmessage)
    {
        prompttext.text = promptmessage;
    }
}
