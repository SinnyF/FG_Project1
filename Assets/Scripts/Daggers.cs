using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Daggers : WeaponMaster
{

    [SerializeField] float delay = 100f;
    float counter = 0;

    void Start()
    {
        speed = speedStart;
        damage = damageStart;
        knockback = knockbackStart;
    }

    void FixedUpdate()
    {
        if (!locked)
        {
            counter += speed * Time.fixedDeltaTime;
        }
        if(counter > delay)
        {
            counter = 0;
            Vector2 direction = FindFirstObjectByType<Player>().getDirection();
            for (int i = 0; i < amount; i++)
            {
                var dagger = Instantiate(model, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                dagger.GetComponent<Weapon>().setStats(damage, knockback, 360, speed/10, pen);
                StartCoroutine(dagger.GetComponent<Dagger>().lifetime(1f));
            }
        }
    }

}
