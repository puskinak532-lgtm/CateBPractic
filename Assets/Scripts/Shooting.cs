using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
public class Shooting : MonoBehaviour
{
    public GraphicRaycaster raycaster;
    public Image reactionImage;
    public Sprite happyKate;
    public Sprite sadKate;
    public int hits;
    public int misses;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PointerEventData pointer = new PointerEventData(EventSystem.current);
            pointer.position = Input.mousePosition;
            List<RaycastResult> results = new List<RaycastResult>();
            raycaster.Raycast(pointer, results);
            bool found = false;
            foreach (RaycastResult result in results)
            {
                if (result.gameObject.name == "Target")
                {
                    hits++;
                    StartCoroutine(ShowKate(happyKate));
                    Debug.Log("Попадание: " + hits);
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                misses++;
                StartCoroutine(ShowKate(sadKate));
                Debug.Log("Промах: " + misses);
            }
        }
    }
    IEnumerator ShowKate(Sprite sprite)
    {
        reactionImage.enabled = true;
        reactionImage.sprite = sprite;
        yield return new WaitForSeconds(2);
        reactionImage.enabled = false;
    }
}