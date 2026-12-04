using UnityEngine;
public class FanController : MonoBehaviour
{
    private Animator animator;
    private readonly int isOn = Animator.StringToHash("IsOn");

    private bool fanIsOn = true;

    private void Start()
    {
        animator = GetComponent<Animator>();

        animator.SetBool(isOn, fanIsOn);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the fan!");

        if (other.GetComponentInParent<CharacterController>() != null)
        {
            Debug.Log("PLAYER TOUCHED FAN!");

            fanIsOn = false;
            animator.SetBool(isOn, fanIsOn);
        }
    }
}
