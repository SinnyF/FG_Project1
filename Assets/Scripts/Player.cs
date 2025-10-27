using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

public class Player : MonoBehaviour
{
    public Animator animator;
    [SerializeField] float speedStart = 1;
    [SerializeField] int maxHealth = 100, level = 1;
    private Vector3 Move = Vector3.zero, direction = Vector3.zero;
    [SerializeField] private float exp = 0;
    [SerializeField] private float health;

    [SerializeField] List<WeaponMaster> weapons;

    [SerializeField] GameObject pause, pickup;

    [SerializeField] RectTransform GUIHealth;
    [SerializeField] RectTransform GUIExp;
    [SerializeField] TMP_Text TextHealth;

    InputAction moveAction;
    private float levelup, prevlevel;
    private float speed;
    float movement;
    bool vertical;
    internal void addEXP(int add)
    {
        exp += add;
        GUIExp.localScale = new Vector3(Mathf.Max((exp - prevlevel) / (levelup - prevlevel), 0), 1, 1);
    }
    void Start()
    {
        speed = speedStart;
        health = maxHealth;
        moveAction = InputSystem.actions.FindAction("Move");
        levelup = level * 100;
        prevlevel = 0;

        GUIExp.localScale = new Vector3(Mathf.Max((exp - prevlevel) / (levelup - prevlevel), 0), 1, 1);
    }

    void Update()
    {
        if (InputSystem.actions.FindAction("Pause").triggered)
        {
            Time.timeScale = 0.0f;
            pause.SetActive(true);
        }

        if(exp >= levelup)
        {
            level++;
            prevlevel = levelup;
            levelup += levelup * 1.1f;
            GUIExp.localScale = new Vector3(Mathf.Max((exp - prevlevel) / (levelup - prevlevel), 0), 1, 1);
            FindFirstObjectByType<UpgradeController>().LevelUP();
        }

        Move.x = moveAction.ReadValue<Vector2>().x;
        Move.y = moveAction.ReadValue<Vector2>().y;
        if (Move.y != 0)
            vertical = true;
        else 
            vertical = false;
        if(Move.x != 0 ||  Move.y != 0)
        {
            direction = Move;
        }
        movement = Move.x;
        animator.SetFloat("movement", movement);
        animator.SetBool("vertical", vertical);
        this.transform.Translate(Move.normalized * speed * Time.deltaTime);
    }

    public Vector2 getDirection()
    {
        return direction;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) {
            //Damage player based on enemy
            health -= collision.gameObject.GetComponent<Enemy>().damage;
            GUIHealth.localScale =  new Vector3 (Mathf.Max(health/maxHealth, 0), 1, 1 );
            TextHealth.text = health.ToString();

            if(health <= 0)
            {
                //if Player dies, handle hiscore and exit to main menu
                health = 0;
                int savedScore = 0;
                int newScore = FindFirstObjectByType<EnemySpawner>().getScore();
                IFormatter formatter = new BinaryFormatter();
                //Check if the file exists and read the previous score
                if (File.Exists("HiScore.bin"))
                {
                    Stream tmp = new FileStream("HiScore.bin", FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                    savedScore = (int)formatter.Deserialize(tmp);
                    tmp.Close();
                }
                //If the previous score is lower, overwrite with new score
                if(savedScore < newScore)
                {
                    Stream stream = new FileStream("HiScore.bin", FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
                    formatter.Serialize(stream, newScore);
                    stream.Close();
                }
                SceneManager.LoadScene("Menu");
            }

        }
    }
    public void upSpeed(float up)
    {
        speed += speedStart * up;
    }

    public void upPickup(float up)
    {
        pickup.GetComponent<CircleCollider2D>().radius *= 1 + up;
    }


}
