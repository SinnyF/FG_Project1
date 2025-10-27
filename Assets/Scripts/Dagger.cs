using System.Collections;
using UnityEngine;

public class Dagger : Weapon
{
    void FixedUpdate()
    {
        Vector2 forward = new Vector2(Mathf.Cos(transform.rotation.z), Mathf.Sin(transform.rotation.z));
        Vector2 moveTo = forward * speed * Time.fixedDeltaTime;
        transform.Translate(moveTo);
        GetComponentInChildren<MeshRenderer>().transform.Rotate(0,0,rotate * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().dealDamage(damage, knockback);
            pen--;
            if (pen <= 0) 
                gameObject.SetActive(false);
        }
    }

    public IEnumerator lifetime(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }

}
