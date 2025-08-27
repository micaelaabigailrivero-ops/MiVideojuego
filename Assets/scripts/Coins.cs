using UnityEditor;
using UnityEngine;

public class Coin : MonoBehaviour
{ 
    public int quantity;

    //sound
    public AudioSource audioSource;
    public AudioClip coinAudioClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory playerInventory = collision.gameObject.GetComponent <PlayerInventory>();
        
        if (playerInventory != null)
        {
            //Añadir 1 coin
            playerInventory.AddCoins(quantity);
            audioSource.clip = coinAudioClip;
            audioSource.Play();

            Destroy(gameObject);
        }

    } }
 
