using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public bool isSoundOn = true;
    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("GameController");
        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    public bool GetSoundOn()
    {
        return isSoundOn;
    }

    public void SetSoundOn(bool isSoundOn)
    {
        this.isSoundOn = isSoundOn;
    }
}
