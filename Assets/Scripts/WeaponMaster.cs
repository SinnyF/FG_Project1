using System.Collections.Generic;
using UnityEngine;

public class WeaponMaster : MonoBehaviour
{
    [SerializeField] protected GameObject model;
    [SerializeField] protected int amount = 0, pen = 1;
    [SerializeField] protected float speedStart = 120, damageStart = 20, knockbackStart = 100;
    protected float speed, damage, knockback;
    public List<Upgrade> upgrades;
    public string wName;
    public bool locked = false;

    public void activate()
    {
        locked = false;
    }
    virtual public void UpgradeAmount(int up)
    {
        amount += up;
    }

    virtual public void UpgradeDamage(float up)
    {
        damage += damageStart * up;
    }

    virtual public void UpgradeKnockback(float up)
    {
        knockback += knockbackStart * up;
    }

    virtual public void UpgradeSpeed(float up)
    {
        speed += speedStart * up;
    }
    virtual public void UpgradePen(int up)
    {
        pen += up;
    }
}
