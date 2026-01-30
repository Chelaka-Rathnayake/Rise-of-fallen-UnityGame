using UnityEngine;

public class Keypad : Interactable
{
    [SerializeField]
    private GameObject door;
    private bool dooropen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    protected override void Interact() //design interaction like animation color etc
    {
        dooropen = !dooropen; 
        door.GetComponent<Animator>().SetBool("Isopen", dooropen);
    }
}
