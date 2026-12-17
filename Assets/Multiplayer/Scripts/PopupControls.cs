using UnityEngine;

public class PopupControls : MonoBehaviour
{
    public static bool isControlsOpen = false;
    [SerializeField] private GameObject _controlsPopup;



    public void PopUpStuff()
    {
        Debug.Log("popup");

        if (_controlsPopup != null)
        {
            _controlsPopup.SetActive(false);
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
