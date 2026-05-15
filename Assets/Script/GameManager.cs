using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
public static GameManager Instance;

    public Transform[] pinPosition;
    public GameObject pinPrefab;
    
    private List<GameObject> pinSpawns = new List<GameObject>();
    private int numeroEssai;
    private int quillesTombeesPremierLancer;
    
    [Header("Paramètres de Jeu")]
    public int nombreDeTourtotal = 3;
    public int presentTour = 1;
    public bool jeuFini;

    [Header("Score")] 
    public int scoreTotal;
    private int bonusSpare = 5;
    private int bonusStrike = 10;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    /// <summary>
    /// Quand la Balle est Lancer
    /// </summary>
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
                scoreTotal += bonusStrike;
                TerminerLeTour();
            }
            else
            {
                UI.Instance.EnJeu();
                ClearPinsTomber();
            }
        }
        else if (numeroEssai == 2)
        {
            scoreTotal += quillesTombeesCeLancer;

            if (IsSpare())
            {
                scoreTotal += bonusSpare;
            }

            TerminerLeTour();
        }
    }
    
    /// <summary>
    /// Fin d'un tour
    /// </summary>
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
            ResetPins();
        }
    }

    /// <summary>
    /// Fin de la Partie
    /// </summary>
    private void FinDePartie()
    {
        jeuFini = true;
        UI.Instance.GameOver();
    }
    
    /// <summary>
    /// Regarde si ses un Strike en regardant si ses bien l'essai 1 et que tout les pins sont tombée (1 strike = +10 point)
    /// </summary>
    /// <returns>Vrai si un strike, Faux si ses pas un strike</returns>
    private bool IsStrike()
    {
        return numeroEssai == 1 && RegarderSiToutPinsTomber();
    }

    /// <summary>
    /// Regarde si ses un Spare en regardant si ses bien l'essai 2 et que tout les pins sont tombée (1 spare = +5 point)
    /// </summary>
    /// <returns>Vrai si un Spare, Faux si ses pas un Spare</returns>
    private bool IsSpare()
    {
        return numeroEssai == 2 && RegarderSiToutPinsTomber();
    }

    /// <summary>
    /// Permet de comptée les Quilles tombées (1 quille = 1 point)
    /// </summary>
    /// <returns>Le nombre de quille tombée</returns>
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
    
    /// <summary>
    /// L'apparition des Pins
    /// </summary>
    public void SpawnPins()
    {
        foreach (Transform t in pinPosition)
        {
            Vector3 spawnPos = new Vector3(t.position.x, 2f, t.position.z);
            
            GameObject nouvelleQuille = Instantiate(pinPrefab, spawnPos, t.rotation);
            
            pinSpawns.Add(nouvelleQuille);
        }
    }
    
    /// <summary>
    /// Reset les Pins
    /// </summary>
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
    
    /// <summary>
    /// Permet de Clear les pins qui sont déja tombée
    /// </summary>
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
    
    /// <summary>
    /// Permet de voir si tout les pins sont tombée pour un strike ou un spare
    /// </summary>
    /// <returns>Vrai si tout les quilles sont tombée, au sinon faux</returns>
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
