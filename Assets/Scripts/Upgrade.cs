using UnityEngine;

public class Upgrade : MonoBehaviour
{
    public enum upgTypes
    {
        SPEED,
        DAMAGE,
        KNOCKBACK,
        AMOUNT,
        PSPEED,
        SCORE,
        PICKUP,
        WEAPON,
        PEN
    }
    public upgTypes type;
    public int max = 4, current = 0;
    public bool done = false;
    public string upgName = "missingname", desc = "missingdesc";
    public WeaponMaster weapon = null;
    public float upAmount = 0.2f;

    private void Start()
    {
        
        switch (type)
        {
            case upgTypes.SPEED:
                desc = "Upgrade speed by " + upAmount * 100 + "%";
                upgName = weapon.wName;
                break;
            case upgTypes.DAMAGE:
                desc = "Upgrade damage by " + upAmount * 100 + "%";
                upgName = weapon.wName;
                break;
            case upgTypes.KNOCKBACK:
                desc = "Upgrade knockback by " + upAmount * 100 + "%";
                upgName = weapon.wName;
                break;
            case upgTypes.AMOUNT:
                desc = "Increase projectiles by " + upAmount ;
                upgName = weapon.wName;
                break;
            case upgTypes.PSPEED:
                desc = "Upgrade movement speed by " + upAmount * 100 + "%";
                upgName = "Player";
                break;
            case upgTypes.SCORE:
                desc = "Gain " + upAmount + " extra score";
                upgName = "Score";
                break;
            case upgTypes.WEAPON:
                desc = "Unlock new weapon";
                upgName = weapon.wName;
                break;
            case upgTypes.PICKUP:
                desc = "Upgrade pickup range by " + upAmount * 100 + "%";
                upgName = "Player";
                break;
            case upgTypes.PEN:
                desc = "Increase projectile penetration by " + upAmount;
                upgName = weapon.wName;
                break;
        }
    }
}
