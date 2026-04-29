using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MessageManager : MonoBehaviour
{
    public Image avatar;
    public TextMeshProUGUI address, goal;

    public void SetUpMessage(string address, string goal, Sprite avatarSprite)
    {
        this.address.text = address;
        this.goal.text = goal;
        avatar.sprite = avatarSprite;
    }
}
