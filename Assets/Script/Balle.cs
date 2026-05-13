using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class Balle : MonoBehaviour
{
    private Vector3 positionDebut;
    private Quaternion rotationDebut;
    private Rigidbody rb;
    
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    
    private bool estLancee = false;
    private float tempsMaximumLancer = 10f;
    
    public HapticImpulsePlayer manetteGauche;
    public HapticImpulsePlayer manetteDroite;

void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        
        positionDebut = transform.position;
        rotationDebut = transform.rotation;
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnBalleAttraper);
        grabInteractable.selectExited.AddListener(OnBalleLancer);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.AddListener(OnBalleAttraper);
        grabInteractable.selectExited.RemoveListener(OnBalleLancer);
    }
    
    private void OnBalleAttraper(SelectEnterEventArgs args)
    {
        CancelInvoke("ForceReset");
        estLancee = false;
        
        Debug.Log("Balle reprise en main : Timer annulé.");
    }

    private void OnBalleLancer(SelectExitEventArgs args)
    {
        if (!estLancee)
        {
            estLancee = true;
            
            Vibration(0.5f, 0.2f);

            Invoke("ForceReset", tempsMaximumLancer);
        }
    }
    
    private void ForceReset()
    {
        if (estLancee)
        {
            Debug.Log("Temps mort : Reset forcé de la balle");
            NotifyGameManager();
        }
    }
    
    /// <summary>
    /// Appel les Vibrations des manettes
    /// </summary>
    /// <param name="amplitude">Amplitude</param>
    /// <param name="duration">La Durée</param>
    public void Vibration(float amplitude, float duration)
    {
        manetteGauche.SendHapticImpulse(amplitude, duration);
        manetteDroite.SendHapticImpulse(amplitude, duration);
    }
    
    public void ResetBall()
    {
        CancelInvoke("ForceReset");
        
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
