using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Customer", menuName = "Customer Info")]
public class ScriptableObjectInfor : ScriptableObject
{
    public string address, goal;
    public Sprite avatar;

}
