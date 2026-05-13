using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
public static GameManager Instance;

    public Transform[] pinPosition;
    public GameObject pinPrefab;
    
    private List<GameObject> pinSpawns = new List<GameObject>();
    private int numeroEssai = 0;
    private int quillesTombeesPremierLancer = 0;
    
    [Header("Paramètres de Jeu")]
    public int nombreDeTourtotal = 3;
    public int presentTour = 1;
    public bool jeuFini = false;
    
    [Header("Score")]
    public int scoreTotal = 0;
    private int bonusSpare = 5;
    private int bonusStrike = 10;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnBalleLancer()
    {
        if (jeuFini) return;
        numeroEssai++;
        
        int quillesTombeesCeLancer = CompterQuillesTombees();
        
        if (numeroEssai == 1)
        {
            quillesTombeesPremierLancer = quillesTombeesCeLancer;
            scoreTotal += quillesTombeesCeLancer;

            if (IsStrike())
            {
                Debug.Log("STRIKE !");
                scoreTotal += bonusStrike;
                TerminerLeTour();
            }
            else
            {
                Debug.Log("Premier lancer : " + quillesTombeesCeLancer + " quilles.");
                ClearPinsTomber();
            }
        }
        else if (numeroEssai == 2)
        {
            scoreTotal += quillesTombeesCeLancer;

            if (IsSpare())
            {
                Debug.Log("SPARE !");
                scoreTotal += bonusSpare;
            }
            else
            {
                Debug.Log("Deuxième lancer : " + quillesTombeesCeLancer + " quilles.");
            }

            TerminerLeTour();
        }
    }
    
    private void TerminerLeTour()
    {
        if (presentTour >= nombreDeTourtotal)
        {
            FinDePartie();
        }
        else
        {
            presentTour++;
            UI.Instance.EnJeu();
            Invoke("ResetPins", 0f);
        }
    }

    private void FinDePartie()
    {
        StopAllCoroutines();
        jeuFini = true;
        UI.Instance.GameOver();
    }
    
    private bool IsStrike()
    {
        return numeroEssai == 1 && RegarderSiToutPinsTomber();
    }

    private bool IsSpare()
    {
        return numeroEssai == 2 && RegarderSiToutPinsTomber();
    }

    private int CompterQuillesTombees()
    {
        int compteur = 0;
        foreach (GameObject pin in pinSpawns)
        {
            if (pin != null && Vector3.Angle(pin.transform.up, Vector3.up) > 5f)
            {
                compteur++;
            }
        }
        return compteur;
    }
    
    public void SpawnPins()
    {
        foreach (Transform t in pinPosition)
        {
            Vector3 spawnPos = new Vector3(t.position.x, 2f, t.position.z);
            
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
