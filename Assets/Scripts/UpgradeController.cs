using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Upgrade;

public class UpgradeController : MonoBehaviour
{
    [SerializeField] List<Upgrade> upgrades = new List<Upgrade>();
    Upgrade choice1 = null, choice2 = null;
    [SerializeField] GameObject GUIUpgrade;
    [SerializeField] TMP_Text choice1Text, choice2Text;
    void Start()
    {
        foreach(Upgrade up in FindObjectsByType<Upgrade>(FindObjectsSortMode.None))
        {
            if(up.type == Upgrade.upgTypes.WEAPON)
            {
                if (up.done)
                {
                    upgrades.AddRange(up.weapon.upgrades);
                    upgrades.Remove(up);
                }
                else
                {
                    upgrades.Add(up);
                }
            }
            else if(up.type == Upgrade.upgTypes.PSPEED || up.type == Upgrade.upgTypes.SCORE || up.type == Upgrade.upgTypes.PICKUP)
            {
                upgrades.Add(up);
            }
        }
    }

    public void LevelUP()
    {
        
        int len = upgrades.Count;
        if (len == 1)
        {
            choice1 = upgrades[0];
            choice2 = upgrades[0];
        }
        else
        {
            int pos = Random.Range(0, len);
            choice1 = upgrades[pos];
            int pos2 = Random.Range(0, len);
            while (pos == pos2)
            {
                pos2 = Random.Range(0, len);
            }
            choice2 = upgrades[pos2];
        }

        Time.timeScale = 0.0f;

        choice1Text.text = choice1.upgName + "\n\n" + choice1.desc;
        choice2Text.text = choice2.upgName + "\n\n" + choice2.desc;

        GUIUpgrade.SetActive(true);
    }

    public void Selection1()
    {
        choice2 = null;
        handleUpgrade(choice1);
    }
    public void Selection2()
    {
        choice1 = null;
        handleUpgrade(choice2);
    }

    private void handleUpgrade(Upgrade up)
    {
        switch (up.type)
        {
            case Upgrade.upgTypes.SPEED:
                up.weapon.UpgradeSpeed(up.upAmount);
                break;
            case Upgrade.upgTypes.DAMAGE:
                up.weapon.UpgradeDamage(up.upAmount);
                break;
            case Upgrade.upgTypes.KNOCKBACK:
                up.weapon.UpgradeKnockback(up.upAmount);
                break;
            case Upgrade.upgTypes.AMOUNT:
                up.weapon.UpgradeAmount((int)up.upAmount);
                break;
            case Upgrade.upgTypes.PSPEED:
                FindFirstObjectByType<Player>().upSpeed(up.upAmount);
                break;
            case Upgrade.upgTypes.SCORE:
                FindAnyObjectByType<EnemySpawner>().addScore((int)up.upAmount);
                break;
            case Upgrade.upgTypes.WEAPON:
                up.weapon.activate();
                break;
            case Upgrade.upgTypes.PICKUP:
                FindFirstObjectByType<Player>().upPickup(up.upAmount);
                break;
            case Upgrade.upgTypes.PEN:
                up.weapon.UpgradePen((int)up.upAmount);
                break;
        }

        up.current++;
        if (up.current == up.max)
        {
            up.done = true;
            upgrades.Remove(up);
        }

        Time.timeScale = 1.0f;
        GUIUpgrade.SetActive(false);
    }

}
