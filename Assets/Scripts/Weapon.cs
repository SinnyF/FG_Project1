using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected float damage, knockback, rotate, speed;
    protected int pen;
    
    public virtual void setStats(float damage, float knockback, float rotate = 0, float speed = 0, int pen = 1)
    {
        this.damage = damage;
        this.knockback = knockback;
        this.rotate = rotate;
        this.speed = speed;
        this.pen = pen;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().dealDamage(damage,knockback);
        }
    }
}
