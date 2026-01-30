using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;
    [SerializeField]
    private float distance = 10f;
    [SerializeField]
    private LayerMask mask;
    private playerUI playerUI;
    private inputmanager inputmanager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<playerlook>().cam;
        playerUI = GetComponent<playerUI>();
        inputmanager = GetComponent<inputmanager>();
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.updatetext(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin , ray.direction * distance);
        RaycastHit hitinfo;
        if (Physics.Raycast(ray,out hitinfo, distance,mask))//reycast enne bool walin
        {
            if (hitinfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable interactable = hitinfo.collider.GetComponent<Interactable>();
                playerUI.updatetext(interactable.promptMessage);

                if (inputmanager.Onfoot.Interact.triggered)
                {
                    interactable.BaseInteract();
                }
            }
        }
    }
}
