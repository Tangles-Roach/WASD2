using UnityEngine;

public class SimpleWASD : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float moveSpeed = 5f;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            move += Vector3.forward;
        if (Input.GetKey(KeyCode.S))
            move += Vector3.back;
        if (Input.GetKey(KeyCode.A))
            move += Vector3.left;
        if (Input.GetKey(KeyCode.D))
            move += Vector3.right;

        if (move != Vector3.zero)
        {
            // Convert to camera-relative direction
            Vector3 camForward = cam.transform.forward;
            Vector3 camRight = cam.transform.right;

            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = (camForward * move.z + camRight * move.x).normalized;

            transform.position += moveDir * moveSpeed * Time.deltaTime;
            transform.forward = moveDir;
        }
        // ✅ Mouse Aiming
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 direction = hit.point - transform.position;
            direction.y = 0; // keep upright

            if (direction != Vector3.zero)
                transform.forward = direction.normalized;
        }
        // Firing Bullet
        if (Input.GetMouseButtonDown(0)) // left mouse click
        {
            // spawn at fire point, facing player direction
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            bullet.GetComponent<Bullet>().Init(transform.forward);
        }
    }
}