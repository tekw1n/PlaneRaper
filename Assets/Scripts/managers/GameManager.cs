using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    [Header("Oyun Durumu")]
    public float gameSpeed = 1f;
    public int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;

        gameSpeed *= 1.02f; // hiz her kestigimiz ucak icin *1.014 artacak
        Debug.Log("skor:" + score + "ve yeni oyun hýzý:" + gameSpeed);
    }


}
