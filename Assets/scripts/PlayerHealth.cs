using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int lives;
    public TextMeshProUGUI livesValueText;
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            DamagePlayer(damage: 1);
        }
    }

    //Hacer daño al jugador
    public void DamagePlayer(int damage)
    {
        lives = lives - damage;
        Debug.Log("Player lives:" + lives);

        if (lives <= 0)
        {
            SceneManager.LoadScene(sceneName: "NivelUno");
        }
        livesValueText.text = lives.ToString();
    }
        
    
}
