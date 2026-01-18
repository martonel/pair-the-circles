using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{

    public Sprite soundOn;
    public Sprite soundOff;

    public Image buttonImage;
    private bool isSoundOn = true;
    private GameManager gameManager;
    private void Start()
    {

        gameManager = GameObject.FindGameObjectsWithTag("GameController")[0].GetComponent<GameManager>();

        AudioListener.volume = gameManager.GetSoundOn() ? 1 : 0;

        buttonImage.sprite = gameManager.GetSoundOn() ? soundOn : soundOff;
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void changeAudio()
    {
        if (isSoundOn)
        {
            buttonImage.sprite = soundOff;
            AudioListener.volume = 0;
            isSoundOn = false;
        }
        else
        {
            buttonImage.sprite = soundOn;
            AudioListener.volume = 1;
            isSoundOn = true;
        }
        Debug.Log("soundOn: " + isSoundOn);
        gameManager.SetSoundOn(isSoundOn);
    }
}
