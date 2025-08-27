using TMPro;
using UnityEditor;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   int coins;
   
   public TextMeshProUGUI coinsValueText;
    
    
    public void AddCoins(int quantity)
    {
        coins = coins + quantity;
        
        coinsValueText.text = coins.ToString();

    }
    
}
