using UnityEngine;
public class pickup : MonoBehaviour
{
    private Player player;
    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }
    private void OnTriggerEnter2D(UnityEngine.Collider2D other)
    {
        if (other.CompareTag("EXP")){
            player.addEXP(10);
            Destroy(other.gameObject);
        }
        if (other.CompareTag("EXP2"))
        {
            player.addEXP(20);
            Destroy(other.gameObject);
        }
    }
}
