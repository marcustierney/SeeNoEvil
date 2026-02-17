using UnityEngine;

public class EnemyAlert : MonoBehaviour
{
    public GameObject alertIcon; 
    public float lookTimeToLose = 5f;

    private float lookTimer = 0f;

    public void SetVisible(bool visible)
    {
        alertIcon.SetActive(visible);
    }

    public void UpdateLookTimer(bool beingLookedAt)
    {
        if (beingLookedAt)
        {
            lookTimer += Time.deltaTime;

            if (lookTimer >= lookTimeToLose)
            {
                Debug.Log("You Lose!");
                //SceneManager.LoadScene("LoseScene");
            }
        }
        else
        {
            lookTimer = 0f;
        }
    }
}