using UnityEngine;
using System.Collections.Generic;

public class PortalDrawer : MonoBehaviour
{
    public Transform playerCamera;
    public GameObject pointPrefab;
    public GameObject portalQuadPrefab;
    public Camera portalViewCamera;
    public GameObject portalHolder;
    private List<Vector3> placedPoints = new List<Vector3>();
    public GameObject currentPortal;
    public LineRenderer lineRenderer;
    public float maxDrawDistance = 8f;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MovePortalCamera();
        }
        if (Input.GetMouseButtonDown(1))
        {
            AddPoint();
        }

        if (placedPoints.Count > 0 && placedPoints.Count < 4)
        {
            PreviewNextEdge();
        }
    }

    void MovePortalCamera()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        RaycastHit hit;
        Vector3 newPosition;
        Debug.DrawRay(ray.origin, ray.direction * 100f, Color.blue, 2f);
        if (Physics.Raycast(ray, out hit, 5f))
        {
            newPosition = hit.point + hit.normal * 0.5f;
            portalHolder.transform.position = newPosition;
        }
        else
        {
            newPosition = playerCamera.position + playerCamera.forward * 5f;
            portalHolder.transform.position = newPosition;
        }
        portalHolder.transform.rotation = playerCamera.rotation;
    }


    void AddPoint()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        RaycastHit hit;
        Vector3 pointPos;

        if (Physics.Raycast(ray, out hit, 5f))
        {
            pointPos = hit.point + hit.normal * 0.01f;
        }
        else
        {
            pointPos = playerCamera.position + playerCamera.forward * 5f;
        }
        placedPoints.Add(pointPos);
        lineRenderer.positionCount = placedPoints.Count;
        lineRenderer.SetPosition(placedPoints.Count - 1, pointPos);

        if (placedPoints.Count == 4) //Close line renderer + draw portal
        {
            lineRenderer.positionCount = 5; 
            lineRenderer.SetPosition(4, placedPoints[0]);
            CreatePortalWindow();
            lineRenderer.positionCount = 0;
        }
    }

    void PreviewNextEdge()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        RaycastHit hit;
        Vector3 previewPoint;
        if (Physics.Raycast(ray, out hit, maxDrawDistance))
        {
            previewPoint = hit.point + hit.normal * 0.01f;
        }
        else
        {
            previewPoint = playerCamera.position + playerCamera.forward * maxDrawDistance;
        }
        lineRenderer.positionCount = placedPoints.Count + 1;
        lineRenderer.SetPosition(placedPoints.Count, previewPoint);
    }

    void CreatePortalWindow()
    {
        //Get rid of old portal
        if (currentPortal != null)
            Destroy(currentPortal);

        //Create the new portal and position 
        GameObject portal = Instantiate(portalQuadPrefab);
        portal.transform.position = placedPoints[0];
        currentPortal = portal;
        Mesh m = new Mesh();
        portal.GetComponent<MeshFilter>().mesh = m;

        //Convert world points into local space relative to portal transform
        Vector3[] localVerts = new Vector3[4];
        for (int i = 0; i < 4; i++)
            localVerts[i] = portal.transform.InverseTransformPoint(placedPoints[i]);

        m.vertices = localVerts;

        Vector2[] uvs = new Vector2[4];
        uvs[0] = new Vector2(0, 0);
        uvs[1] = new Vector2(1, 0);
        uvs[2] = new Vector2(1, 1);
        uvs[3] = new Vector2(0, 1);
        m.uv = uvs;

        m.triangles = new int[] { 0, 1, 2, 0, 2, 3 };
        m.RecalculateNormals();
        m.RecalculateBounds();
        placedPoints.Clear();

        //Assign the mesh to the collider for player raycasts
        MeshCollider meshCollider = portal.GetComponent<MeshCollider>();
        if (meshCollider == null)
            meshCollider = portal.AddComponent<MeshCollider>();

        meshCollider.sharedMesh = m;
        meshCollider.convex = false;
        meshCollider.isTrigger = false;
    }

    public bool TryRaycastThroughPortal(Ray ray, RaycastHit hit, out RaycastHit redirectedHit)
    {
        redirectedHit = new RaycastHit();
        if (currentPortal == null || portalViewCamera == null)
        {
            return false;
        }

        if (hit.collider.gameObject != currentPortal && hit.collider.transform.parent != currentPortal)
        {
            return false;
        }
        Debug.DrawLine(ray.origin, hit.point, Color.green, 2f);
        //Convert hit point to portal-local space
        Vector3 localPoint = currentPortal.transform.InverseTransformPoint(hit.point);
        //Convert local point to world space relative to portal camera
        Vector3 newWorldPoint = portalViewCamera.transform.TransformPoint(localPoint);
        //Fire ray from portal camera to the mapped point in the other world
        Vector3 newRayDirection = (newWorldPoint - portalViewCamera.transform.position).normalized;
        Ray redirectedRay = new Ray(portalViewCamera.transform.position, newRayDirection);
        if (Physics.Raycast(redirectedRay, out RaycastHit newHit, 100f))
        {
            redirectedHit = newHit;
            Debug.DrawLine(redirectedRay.origin, newHit.point, Color.red, 2f);
            return true;
        }

        return false;
    }
}
