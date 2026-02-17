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

        foreach (GameObject enemy in enemies)
        {
            EnemyAlert enemyAlert = enemy.GetComponent<EnemyAlert>();
            Vector3 viewportPos = playerCamera.WorldToViewportPoint(enemy.transform.position);
            bool isVisible = viewportPos.z > 0 && viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1;
            bool enemyVisible = false;
            if (isVisible)
            {
                Ray ray = new Ray(playerCamera.transform.position,
                    (enemy.transform.position - playerCamera.transform.position).normalized);

                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    if (hit.transform.CompareTag("Enemy"))
                    {
                        enemyVisible = true;
                    }
                }
            }
            bool beingLookedAt = isVisible && enemyVisible;
            enemyAlert.SetVisible(beingLookedAt);
            enemyAlert.UpdateLookTimer(beingLookedAt);
        }
    }
}