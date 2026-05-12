using UnityEngine;

public class Animation : MonoBehaviour
{
    Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    } 
    public void PlayBoolAnim(string name,bool canPlay)
    {
        if (anim != null)
        {
            anim.SetBool(name, canPlay);
        }
    }
    public void PlayTriggerAnim(string name)
    {
        if (anim != null)
        {
            anim.SetTrigger(name);
        }
    }
}

