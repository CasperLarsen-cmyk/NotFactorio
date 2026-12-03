using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class RTSCam : MonoBehaviour
{
    public Camera minimapCam;
    public LineRenderer cameraOutline;
    public float downAngle = 55;
    public float distance = 20;
    public float zoomFactor = 0.8f;
    public int zoomLevels = 4;
    public float speed = 10f;
    public float speedModifer = 4f;
    public float rotateIncrements = 45f;

    public float lerpFactor = 0.4f;

    bool _suppressMouse;
    public bool SupressMouse {
        get => _suppressMouse;
        set
        {
            _suppressMouse = value;
            if (mousePan)
            {
                panMouse = Vector3.zero;
                mousePan = false;
            }
        }
    }

    bool mousePan = false;
    Vector3 panMouse = Vector3.zero;
    Vector3 panWASD;

    Vector3 actualPoint;
    Vector3 targetPoint;
    float actualAngle;
    float targetAngle;
    float actualZoomLevel;
    float targetZoomLevel;
    float actualDistance;
    float targetDistance;
    
    void Start()
    {
        actualPoint = transform.position;
        actualAngle = targetAngle;
        actualZoomLevel = targetZoomLevel;
        actualDistance = distance * Mathf.Pow(zoomFactor, actualZoomLevel);

        if (cameraOutline != null)
        {
            cameraOutline.positionCount = points.Length;
            cameraOutline.loop = true;
        }
    }

    readonly Vector3[] fDirs = new Vector3[4];
    readonly Vector3[] points = new Vector3[4];

    void Update()
    {
        var distanceScale = Mathf.Pow(zoomFactor, actualZoomLevel);
        var moveDir = Quaternion.Euler(0, actualAngle, 0) * (panWASD + panMouse) * distanceScale * speed;

        targetPoint += moveDir * Time.deltaTime;

        actualPoint = Vector3.Lerp(actualPoint, targetPoint, lerpFactor);
        actualAngle = Mathf.LerpAngle(actualAngle, targetAngle, lerpFactor);
        actualZoomLevel = Mathf.Lerp(actualZoomLevel, targetZoomLevel, lerpFactor);
        targetDistance = distance * distanceScale;
        actualDistance = Mathf.Lerp(actualDistance, targetDistance, lerpFactor);

        //Camera.main.transform.eulerAngles = new Vector3(downAngle, actualAngle, 0);
        Camera.main.transform.eulerAngles = new Vector3(math.lerp(75, 15, Sigmoid(2f, actualZoomLevel)), actualAngle, 0);
        Camera.main.transform.position = actualPoint + actualDistance * -1 * Camera.main.transform.forward;
        
        if (minimapCam)
        {
            float distance = float.PositiveInfinity;
            GameObject near = null;
            var towers = GameObject.FindGameObjectsWithTag("Tower");
            foreach (var tower in towers)
            {
                var d = Vector3.Distance(actualPoint, tower.transform.position);
                if (d < distance)
                {
                    distance = d;
                    near = tower;
                }
            }
            
            if (near)
            {
                minimapCam.orthographicSize = 32 * distanceScale;
                var edgeH = near.transform.localScale.x / 2 - minimapCam.orthographicSize;
                var edgeV = near.transform.localScale.z / 2 - minimapCam.orthographicSize;
                var minPos = new Vector3(near.transform.position.x - edgeH, 200, near.transform.position.z - edgeV);
                var maxPos = new Vector3(near.transform.position.x + edgeH, 200, near.transform.position.z + edgeV);
                minimapCam.transform.position = Vector3.Max(minPos, Vector3.Min(maxPos, actualPoint));
            }

            if (cameraOutline)
            {
                var plane = new Plane(Vector3.up, new Vector3(0, 0, 0));
                var camera = Camera.main;
                camera.CalculateFrustumCorners(new Rect(0, 0, 1, 1), camera.farClipPlane, Camera.MonoOrStereoscopicEye.Mono, fDirs);
                for(int i = 0; i < fDirs.Length; i++)
                {
                    Ray ray = new Ray(camera.transform.position, camera.transform.TransformVector(fDirs[i]));
                    plane.Raycast(ray, out float fDist);
                    if (ray.direction.y < 0) points[i] = ray.GetPoint(fDist) + Vector3.up;
                    else
                    {
                        points[i] = camera.transform.position + ray.direction * 10000;
                        points[i].y = 0;
                    }
                }

                cameraOutline.widthMultiplier = distanceScale;
                cameraOutline.SetPositions(points);
            }

            //minimapCam.transform.position = actualPoint + new Vector3(0, 100, 0);
            //minimapCam.orthographicSize = 32 * distanceScale;
        }
    }

    public void OnMove(InputValue input)
    {
        if (input.Get() != null)
        {
            var tmp = (Vector2)input.Get();
            panWASD = new Vector3(tmp.x, 0, tmp.y);
        }
        else panWASD = Vector2.zero;
    }

    public void OnMoveFast(InputValue input)
    {
        if (input.Get() == null) { speed /= 5; return; };
        speed *= 5;
    }

    public void OnRotateCamera(InputValue input)
    {
        if (input.Get() == null) return;
        targetAngle += rotateIncrements * (float)input.Get();
    }

    public void OnZoom(InputValue input)
    {
        if (input.Get() == null) return;
        targetZoomLevel = Mathf.Clamp(targetZoomLevel + (float)input.Get(), -zoomLevels, zoomLevels);
    }

    Vector2 dragStart = Vector2.zero;
    public void OnMouseRight(InputValue input)
    {
        if (input.Get() == null) {
            panMouse = Vector3.zero;
            mousePan = false;
        }
        else {
            dragStart = Mouse.current.position.value;
            mousePan = true;
        }
    }

    public void OnMouseMove(InputValue input)
    {
        if (input.Get() == null) return;
        if (!mousePan || SupressMouse) return;
        if (panMouse.magnitude == 0 && (Mouse.current.position.value - dragStart).magnitude < Screen.dpi / 3) return;

        var tmp = (Vector2)input.Get();
        panMouse += new Vector3(tmp.x, 0, tmp.y) / Screen.dpi;
    }

    public float Sigmoid(float exponent, float x)
    {
        return 1 / (1 + math.pow(exponent, -x));
    }
}
