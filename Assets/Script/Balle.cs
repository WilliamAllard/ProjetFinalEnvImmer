using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Balle : MonoBehaviour
{
    private Vector3 positionDebut;
    private Quaternion rotationDebut;
    private Rigidbody rb;
    
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        
        positionDebut = transform.position;
        rotationDebut = transform.rotation;
    }

    private void OnEnable()
    {
        grabInteractable.selectExited.AddListener(OnBallReleased);
    }

    private void OnDisable()
    {
        grabInteractable.selectExited.RemoveListener(OnBallReleased);
    }

    private void OnBallReleased(SelectExitEventArgs args)
    {
        Debug.Log("La balle a été lâchée !");
    }
    
    public void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        transform.position = positionDebut;
        transform.rotation = rotationDebut;
        
        rb.isKinematic = false; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FinPiste"))
        {
            Invoke("NotifyGameManager", 3f);
        }
    }

    private void NotifyGameManager()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnBalleLancer();
        }
        ResetBall();
    }
}
