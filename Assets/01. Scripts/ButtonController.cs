using UnityEngine;
using UnityEngine.Events;

public class ButtonController : MonoBehaviour
{
    [SerializeField] CageController cageController;
    [SerializeField] UnityEvent onTriggerEnter;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("trigger");
            onTriggerEnter.Invoke();
            gameObject.SetActive(false);
        }
    }
}
