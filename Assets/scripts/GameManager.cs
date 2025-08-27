using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI coinsValueText;
    public TextMeshProUGUI livesValueText;
    public TextMeshProUGUI _timerText;
    
    
    public int timeToFinish;
    int _timer;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //CERRAR EL JUEGO
        {
            Application.Quit();
        }


        if (Input.GetKeyDown(KeyCode.R)) //REINICIAR EL JUEGO
        {
            SceneManager.LoadScene(sceneName: "NivelUno");
        }

        _timer = (int)Time.time;
        _timerText.text = _timer.ToString();

        if (_timer >= timeToFinish)
        {
            //PERDISTE
        } 
    }

    
    
}
