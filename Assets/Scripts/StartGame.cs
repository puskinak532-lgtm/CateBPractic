using UnityEngine;
public class StartGame : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject target;
    public GameObject crosshair;
    public void StartPlaying()
    {
        startPanel.SetActive(false);
        target.SetActive(true);
        crosshair.SetActive(true);
    }
}