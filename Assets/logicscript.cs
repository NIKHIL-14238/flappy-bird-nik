using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class logicscript : MonoBehaviour
{
  public int playerscore;  
  public Text scoreText;
  public GameObject gameOverScreen; 

[ContextMenu("Increase Score")]
  public void addscore()
  {
    playerscore=playerscore+1;
    scoreText.text=playerscore.ToString();
  }
  public void restartgame()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);

  }
  public void gameOver()
  {
    gameOverScreen.SetActive(true);

  }
    
}
