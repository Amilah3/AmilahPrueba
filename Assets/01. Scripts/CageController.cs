using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CageController : MonoBehaviour
{
    [SerializeField] bool isOpen;

    [SerializeField] GameObject cage;

    [SerializeField] Transform openPosition;
    [SerializeField] Transform closePosition;
    [SerializeField] UnityEvent onTriggerEnter1;

    [SerializeField] GameObject youWinPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            Debug.Log("trigger");
            onTriggerEnter1.Invoke();
        }
    }
    public void OpenDoor()
    {
        isOpen = true;
        cage.transform.position = openPosition.position;
    }

    public void CloseDoor()
    {
        isOpen = false;

        cage.transform.position = closePosition.position;
    }
}
