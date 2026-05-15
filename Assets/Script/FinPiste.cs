using UnityEngine;

public class FinPiste : MonoBehaviour
{
    /// <summary>
    /// Vérifier que la Balle est biens passer pour lancée le processesue de vérification des quilles
    /// </summary>
    /// <param name="other">Le collider qui est rentré</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            GameManager.Instance.OnBalleLancer();
        }
    }
}
