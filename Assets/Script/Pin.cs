using UnityEngine;

public class Pin : MonoBehaviour
{
    public static Pin Instance;

    public int Point;
    
    /// <summary>
    /// Singleton
    /// </summary>
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}
