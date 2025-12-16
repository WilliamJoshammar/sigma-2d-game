using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{

    [SerializeField] private AudioSource collectSound;

    [SerializeField] private TextMeshProUGUI text;

    private int points = 0;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Fruit")
        {
            Destroy(collision.gameObject);
            points++;
            text.text = "Fruits: " + points;
            collectSound.Play();
        }
    }

}
