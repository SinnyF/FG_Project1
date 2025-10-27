using System.Collections;
using UnityEngine;
public class Enemy : MonoBehaviour
{
    [SerializeField] private float maxHealth, speed;
    [SerializeField] private GameObject drop;
    [SerializeField] private Material damaged;
    [SerializeField] private int dropAmount;
    [SerializeField] Animator animator;
    Player player;

    private float health;

    public float damage = 1;
    public int cost = 5;


    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    private void OnEnable()
    {
        health = maxHealth;
    }

    void FixedUpdate()
    {
        float mod;
        if (Vector2.Distance(transform.position, player.transform.position) > 30) mod = 20;
        else mod = 1;
        Vector2 moveTo = Vector2.MoveTowards(this.transform.position, player.transform.position, speed * Time.fixedDeltaTime * mod);
        animator.SetFloat("left", transform.position.x-player.transform.position.x);
        this.transform.position = moveTo;
    }

    public void dealDamage(float damage, float knockback)
    {
        if (health <= damage) 
        {
            for(int i = 0; i < dropAmount; i++)
            {
                Vector2 point = transform.position;
                point.x += Random.Range(-1, 1);
                point.y += Random.Range(-1, 1);
                Instantiate(drop, point, transform.rotation);
            }
            
            gameObject.SetActive(false);
            //transform.SetPositionAndRotation(new Vector2(1000,1000), Quaternion.identity);
            FindFirstObjectByType<EnemySpawner>().TempEnemyDeathHandling(this);
        }

        else
        {
            health -= damage;
            Vector2 moveTo = transform.position - player.transform.position;
            moveTo.Normalize();
            gameObject.GetComponent<Rigidbody2D>().AddForce(moveTo * knockback);
        }
    }

    private IEnumerator undamage()
    {
        yield return new WaitForSeconds(0.1f);
        gameObject.GetComponentInChildren<SpriteRenderer>().sharedMaterial.color = Color.white;
    }
    
}
