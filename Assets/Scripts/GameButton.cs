using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameButton : MonoBehaviour
{
    [SerializeField] private Button button;

    [SerializeField] private AudioClip buttonPress;

    void Awake()
    {
        button.onClick.AddListener(ButtonClicked);
    }

    private void ButtonClicked()
    {
        SoundManager.instance.PlaySoundClip(buttonPress, transform, 0.2f, 1f);
    }
}
