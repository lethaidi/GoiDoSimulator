using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCAnimation : MonoBehaviour
{
    public List<Animator> animation = new List<Animator>();
    public bool isJump = false;

    void Update()
    {
        if (isJump)
        {
            StartCoroutine(SetUpDefautPosition());
            isJump = false;
        }
    }
    public void PlayStartJump()
    {
        foreach (Animator anim in animation)
        {
            anim.SetBool("isJump", true);
        }
    }
    public void PlayEndJump()
    {
        foreach (Animator anim in animation)
        {
            anim.SetBool("isJump", false);
        }
    }
    IEnumerator SetUpDefautPosition()
    {
        yield return new WaitForSeconds(0.5f);
        foreach (Animator anim in animation)
        {
            anim.transform.position = new Vector3(0f, 0f, 0f);
        }
    }
    
}
