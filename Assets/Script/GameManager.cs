using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
public static GameManager Instance;

    public Transform[] pinPosition;
    public GameObject pinPrefab;
    
    private List<GameObject> pinSpawns = new List<GameObject>();
    private int numeroEssai = 0;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    private void Start()
    {
        SpawnPins();
    }

    public void OnBalleLancer()
    {
        numeroEssai++;
        Debug.Log("Essai numéro : " + numeroEssai);

        if (IsStrike() || numeroEssai >= 2)
        {
            Debug.Log(IsStrike() ? "STRIKE !" : "Fin du tour.");
            ResetPins();
        }
        else
        {
            Debug.Log("Deuxième chance...");
            ClearPinsTomber();
        }
    }
    
    public void SpawnPins()
    {
        foreach (Transform t in pinPosition)
        {
            Vector3 spawnPos = new Vector3(t.position.x, 0.35f, t.position.z);
            
            GameObject nouvelleQuille = Instantiate(pinPrefab, spawnPos, t.rotation);
            
            pinSpawns.Add(nouvelleQuille);
        }
    }
    
    public void ResetPins()
    {
        numeroEssai = 0;
        
        foreach (GameObject pin in pinSpawns)
        {
            if (pin != null) Destroy(pin);
        }
        
        pinSpawns.Clear();
        
        SpawnPins();
    }
    
    private void ClearPinsTomber()
    {
        for (int i = pinSpawns.Count - 1; i >= 0; i--)
        {
            if (pinSpawns[i] != null)
            {
                if (Vector3.Angle(pinSpawns[i].transform.up, Vector3.up) > 5f)
                {
                    Destroy(pinSpawns[i]);
                    pinSpawns.RemoveAt(i);
                }
            }
        }
    }

    private bool IsStrike()
    {
        return pinSpawns.Count == 0 || RegarderSiToutPinsTomber();
    }

    private bool RegarderSiToutPinsTomber()
    {
        if (pinSpawns.Count == 0) return true;

        foreach (GameObject pin in pinSpawns)
        {
            if (pin != null)
            {
                if (Vector3.Angle(pin.transform.up, Vector3.up) < 5f)
                    return false; 
            }
        }
        return true;
    }
}
