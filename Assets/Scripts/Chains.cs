using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Chains : WeaponMaster
{
    List<GameObject> ChainList = new List<GameObject>();
    
    void Start()
    {
        speed = speedStart;
        damage = damageStart;
        knockback = knockbackStart;
        UpgradeAmount();
    }

    void Update()
    {
        transform.Rotate(0,0,-speed * Time.deltaTime);
    }

    override public void UpgradeAmount(int up = 1)
    {
        GameObject newchain = Instantiate(model, transform);
        newchain.GetComponent<Weapon>().setStats(damage, knockback);
        ChainList.Add(newchain);
        float rotate = 0;
        foreach (GameObject chain in ChainList)
        {
            chain.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.Euler(0,0,rotate));
            rotate += 360f / ChainList.Count;
        }
    }

    public new void UpgradeDamage(float up)
    {
        damage += damageStart * up;
        foreach (GameObject chain in ChainList)
        {
            chain.GetComponent<Weapon>().setStats(damage, knockback);
        }
    }

    public new void UpgradeKnockback(float up)
    {
        knockback += knockbackStart * up;
        foreach (GameObject chain in ChainList)
        {
            chain.GetComponent<Weapon>().setStats(damage, knockback);
        }
    }

}
