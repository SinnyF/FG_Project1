using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> EnemyBase;
    [SerializeField] float income = 5;
    [SerializeField] TMP_Text textScore;
    
    private GameObject player;
    private float budget = 0;
    private int active = 0, trigpoint = 20, group = 20, score = 0;
    void Start()
    {
        Vector2 test1 = new Vector2 (0, 0);
        Vector2 test2 = test1;
        test2.y=1;

        //enemies = new List<GameObject>();
        //AddGroup();
        player = FindFirstObjectByType<Player>().gameObject;
    }

    public int getScore()
    {
        return score;
    }

    public void addScore(int add)
    {
        score += add;
        textScore.text = score.ToString();
    }

    private void FixedUpdate()
    {

        //if(active > enemies.Count - 20)
        //{
        //    AddGroup();
        //}

        budget += income * Time.fixedDeltaTime;
        
        if (budget > trigpoint)
        {
            GameObject enemyType = EnemyBase[Random.Range(0, EnemyBase.Count)];



            trigpoint++;
            
            int amount = (int)Random.Range(1f, budget / enemyType.GetComponent<Enemy>().cost);
            amount = Mathf.Min(amount, 20);
            budget -= amount * enemyType.GetComponent<Enemy>().cost;

            Vector2 radius = player.transform.position;

            int distance = Random.Range(40, 20);
            int direction = Random.Range(0, 359);

            radius.x += Mathf.Cos(direction) * distance;
            radius.y += Mathf.Sin(direction) * distance;
            
            SpawnEnemies(amount, radius, enemyType);
        }

    }

    void SpawnEnemies(int amount, Vector2 point, GameObject enemyType)
    {
        int count = 0;
        while (count < amount)
        {
            GameObject enemy = Instantiate(enemyType, new Vector2(1000, 1000), Quaternion.identity);
            point.x += Random.Range(-3, 3);
            point.y += Random.Range(-3, 3);
            count++;
            //active++;
            enemy.SetActive(true);
            enemy.transform.position = point;

        }
    }

    void AddGroup()
    {
        for (int i = 0; i < group; i++)
        {
            //GameObject setup = Instantiate(EnemyBase, new Vector2(1000, 1000), Quaternion.identity);
            //setup.SetActive(false);
            //enemies.Add(setup);
        }

    }

    public void TempEnemyDeathHandling(Enemy enemy)
    {
        //active--;
        income += 0.01f * enemy.cost;
        addScore(enemy.cost);
        Destroy(enemy.gameObject);
    }

}
