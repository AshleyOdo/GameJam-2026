using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDanger : MonoBehaviour
{
    public int currentDangerLevel;
    public int maxDangerLevel;
    public Slider slider;

    void Start()
    {
        currentDangerLevel = maxDangerLevel;
        slider.maxValue = maxDangerLevel;
        slider.value = currentDangerLevel;
    }

    public void ChangeDangerLevel(int amount)
    {
        currentDangerLevel += amount;
        slider.value = currentDangerLevel;

        if (currentDangerLevel <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
