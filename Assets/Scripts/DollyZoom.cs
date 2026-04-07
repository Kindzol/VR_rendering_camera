using UnityEngine;

public class DollyZoom : MonoBehaviour
{
    private float initial_distance; 
    private float initial_field_of_view; 
    public float zoom_speed = 2f; 

    private Camera camera;
    public Transform target; 

    void Start()
    {
        camera = GetComponent<Camera>();
        initial_distance = Vector3.Distance(transform.position, target.position);
        initial_field_of_view = camera.fieldOfView;
    }

    void Update()
    {

        if (camera.fieldOfView <= 60f && camera.fieldOfView >=20f)
        {
            transform.Translate(Vector3.back * zoom_speed * Time.deltaTime);

            float current_distance = Vector3.Distance(transform.position, target.position);

            camera.fieldOfView = initial_field_of_view * (initial_distance / current_distance);
        }
        return;
               

    }
}
