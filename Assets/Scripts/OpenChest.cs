using System;
using UnityEngine;

public class OpenChest : MonoBehaviour
{

    private SpriteRenderer spriteRenderer;
    public Sprite openChest;
    public GameObject coin;
    private Boolean closed = true;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (closed)
        {
            closed = false;
            spriteRenderer.sprite = openChest;
            var coinObject = Instantiate(coin, transform);
            coinObject.GetComponent<SpriteRenderer>().sortingOrder = 12;
            coinObject.transform.localPosition = new Vector3(0, 0.96f, 0);
        }
    }
}
