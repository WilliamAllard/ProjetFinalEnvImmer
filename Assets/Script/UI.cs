using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    public static UI Instance;
    public enum EtatJeu { Debut, EnJeu, GameOver }
    private EtatJeu etatActuel;
    
    public GameObject canvasDebut;
    public GameObject canvasEnJeu;
    public GameObject canvasFin;
    
    [Header("TextFin")]
    public TMP_Text scoreTextFin;
    
    [Header("TextEnJeu")]
    public TMP_Text scoreTextEnJeu;
    public TMP_Text tourRestant;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ChangerEtat(EtatJeu.Debut);
    }
    
    /// <summary>
    /// Permet le Changement d'état du Enum
    /// </summary>
    /// <param name="nouvelEtat">Le Nouvel état que le Jeu veux aller</param>
    public void ChangerEtat(EtatJeu nouvelEtat)
    {
        etatActuel = nouvelEtat;
        canvasDebut.SetActive(etatActuel == EtatJeu.Debut);
        canvasEnJeu.SetActive(etatActuel == EtatJeu.EnJeu);
        canvasFin.SetActive(etatActuel == EtatJeu.GameOver);
    }

    /// <summary>
    /// Permet de Jouer en Changent l'état. 
    /// </summary>
    public void Jouer()
    {
        ChangerEtat(EtatJeu.EnJeu);
        EnJeu();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SpawnPins();
        }
    }

    /// <summary>
    /// Permet de Rejouer
    /// </summary>
    public void ReJouer()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.presentTour = 1;
            GameManager.Instance.scoreTotal = 0;
            
            ChangerEtat(EtatJeu.EnJeu);
            EnJeu();
            
            GameManager.Instance.SpawnPins();
        }
        ChangerEtat(EtatJeu.EnJeu);
        EnJeu();
    }

    /// <summary>
    /// Fin de Partie 
    /// </summary>
    public void GameOver()
    {
        ChangerEtat(EtatJeu.GameOver);
        scoreTextFin.text = "Score Final : " + GameManager.Instance.scoreTotal;
    }

    /// <summary>
    /// Affichage du score en Jeu
    /// </summary>
    public void EnJeu()
    {
        scoreTextEnJeu.text = "Score : " + GameManager.Instance.scoreTotal;
        tourRestant.text = "Tour : " + GameManager.Instance.presentTour;
    }
    
    /// <summary>
    /// Alt-F4
    /// </summary>
    public void Quitter()
    {
        Application.Quit();
    }
}
