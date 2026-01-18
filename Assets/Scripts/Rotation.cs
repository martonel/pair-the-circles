using UnityEngine;
using UnityEngine.UI;

public class Rotation : MonoBehaviour
{
    public Image leftBtn;
    public Image rightBtn;

    public Color redColor;
    public Color greenColor;

    public bool isRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftBtn.color= redColor;
        rightBtn.color = greenColor;
    }
    public void LeftBtnDown()
    {
        leftBtn.color = greenColor;
        rightBtn.color = redColor;
        isRight = false;
    }

    public void RightBtnDown()
    {
        leftBtn.color = redColor;
        rightBtn.color = greenColor;
        isRight = true;
    }
}
