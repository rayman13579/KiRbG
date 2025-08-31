using UnityEngine;

public class ShowTouch : MonoBehaviour
{
    void Update()
    {
        if (Input.touchCount > 0)
        {
            var touchPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            transform.position = new Vector3(touchPos.x, touchPos.y, transform.position.z);
        }
    }
}