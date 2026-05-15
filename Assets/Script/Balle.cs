using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


[RequireComponent(typeof(XRGrabInteractable))]
public class Balle : MonoBehaviour
{
    private Vector3 positionDebut;
    private Quaternion rotationDebut;
    private Rigidbody rb;
    
    private XRGrabInteractable grabInteractable;
    
    private bool estLancee = false;
    private float tempsMaximumLancer = 10f;
    
    public HapticImpulsePlayer manetteGauche;
    public HapticImpulsePlayer manetteDroite;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        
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
    
    /// <summary>
    /// Quand la balle est attrapée, permet d'arréter le Timer
    /// </summary>
    /// <param name="args"></param>
    private void OnBalleAttraper(SelectEnterEventArgs args)
    {
        CancelInvoke("ForceReset");
        estLancee = false;
    }

    /// <summary>
    /// Quand la Balle est lancée, un timer se lance et après le temps écouler la balle se reset (Comme si la balle tombe dans le Dalo)
    /// </summary>
    /// <param name="args"></param>
    private void OnBalleLancer(SelectExitEventArgs args)
    {
        if (!estLancee)
        {
            estLancee = true;
            
            Vibration(0.5f, 0.2f);

            Invoke("ForceReset", tempsMaximumLancer);
        }
    }
    
    /// <summary>
    /// Permet de forcée le Reset du Jeu (Soit en avancent un essaie ou en changeant le Tour)
    /// </summary>
    private void ForceReset()
    {
        if (estLancee)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBalleLancer();
            }
            ResetBall();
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
    
    /// <summary>
    /// Permet de Reset la Balle a sont point d'origne et stop le Timer
    /// </summary>
    public void ResetBall()
    {
        CancelInvoke("ForceReset");
        
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        transform.position = positionDebut;
        transform.rotation = rotationDebut;
        
        rb.isKinematic = false; 
    }

    /// <summary>
    /// Regarde si la la balle est passée dans le Trigger et reset la Balle
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FinPiste"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBalleLancer();
            }
            ResetBall();
        }
    }
}
