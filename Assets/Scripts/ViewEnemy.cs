using UnityEngine;
public class ViewEnemy : MonoBehaviour
{
    public Camera playerCamera;
    public float lookTimeToLose = 3f;
    public LayerMask enemyLayer;
    private float lookTimer = 0f;

    void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        bool enemyVisible = false;

        foreach (GameObject enemy in enemies)
        {
            Vector3 viewportPos = playerCamera.WorldToViewportPoint(enemy.transform.position);
            bool isVisible = viewportPos.z > 0 && viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1;

            if (isVisible)
            {
                Ray ray = new Ray(playerCamera.transform.position,
                    (enemy.transform.position - playerCamera.transform.position).normalized);

                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    if (hit.transform.CompareTag("Enemy"))
                    {
                        enemyVisible = true;
                        break;
                    }
                }
            }
        }
        if (enemyVisible)
        {
            lookTimer += Time.deltaTime;

            if (lookTimer >= lookTimeToLose)
            {
                LoseGame();
            }
        }
        else
        {
            lookTimer = 0f;
        }
    }

    void LoseGame()
    {
        Debug.Log("You Lose!");
        //SceneManager.LoadScene("LoseScene");
    }
}