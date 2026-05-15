using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Pin : MonoBehaviour
{
    [Header("Audio")] 
    [SerializeField] private AudioClip sonFall;
    
    private AudioSource audioSource;
    
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
    }
    
    /// <summary>
    /// Vérifier si la Balle est rentré en collision avec la quille pour jouer un son
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Balle"))
        {
            if (sonFall != null)
            {
                audioSource.PlayOneShot(sonFall);
            }
        }
    }
}
