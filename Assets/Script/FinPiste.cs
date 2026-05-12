using UnityEngine;

public class FinPiste : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            Invoke("NotifyGameManager", 3f);
        }
    }

    void NotifyGameManager()
    {
        GameManager.Instance.OnBalleLancer();
    }
}
