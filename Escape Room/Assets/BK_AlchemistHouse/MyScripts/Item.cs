using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject handCursor;

    private void Awake()
    {
        instance = this;
    }

    public void SetHandCursor(bool state)
    {
        handCursor.SetActive(state);
    }
}