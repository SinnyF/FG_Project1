using UnityEngine;
public class oscilator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float amplitude;
    [SerializeField] private float speed;
    private float counter = 0;

    void Update()
    {
        counter += speed * Time.deltaTime;
        this.transform.Rotate(new Vector3(0, rotationSpeed, 0) * Time.deltaTime);
        this.transform.SetLocalPositionAndRotation(new Vector3(0, 0 , Mathf.Sin(counter * speed) * (amplitude / 10)), transform.rotation);
    }
}
