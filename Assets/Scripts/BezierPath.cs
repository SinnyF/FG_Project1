using Unity.VisualScripting;
using UnityEngine;

public class FCBezierPath : MonoBehaviour
{
    [SerializeField] Transform Start, End, ModStart, ModEnd, point;
    [SerializeField] float speed;
    private float path = 0;
    // Update is called once per frame
    void Update()
    {

        path += speed * Time.deltaTime;
        if (path > 1) 
            path = 0;
        point.position = Vector3.Lerp(
            Vector3.Lerp(Vector3.Lerp(Start.position,ModStart.position,path), Vector3.Lerp(ModStart.position, ModEnd.position, path), path),
            Vector3.Lerp(Vector3.Lerp(ModStart.position, ModEnd.position, path), Vector3.Lerp(ModEnd.position,End.position,path), path), path);
    }
}
