using UnityEngine;

public class Grid : MonoBehaviour
{
    private void OnTriggerExit2D(UnityEngine.Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Vector2 pos = transform.position;
            Vector2 direction = pos - (Vector2)other.transform.position;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                if (direction.x > 0)
                {
                    pos.x -= 20;
                    transform.SetPositionAndRotation(pos, Quaternion.identity);
                }
                else
                {
                    pos.x += 20;
                    transform.SetPositionAndRotation(pos, Quaternion.identity);
                }
            }
            else
            {
                if (direction.y > 0)
                {
                    pos.y -= 20;
                    transform.SetPositionAndRotation(pos, Quaternion.identity);
                }
                else
                {
                    pos.y += 20;
                    transform.SetPositionAndRotation(pos, Quaternion.identity);
                }
            }
            
        }
    }

}
