using System.Runtime.CompilerServices;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 1.5f;
    public GameObject snowBallPrefab;
    private Player player;

    public float throwInterval = 2f;
    private float throwTimer;

    private int health = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        throwTimer = throwInterval;
        player = FindFirstObjectByType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        EnemyMovement();
    }

    void EnemyMovement()
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);
        throwTimer -= Time.deltaTime;

        if(distance < 10 && distance > 3)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
        if(throwTimer <= 0 && distance < 8) // csak közelről dobjon
        {
            Vector2 dir = player.transform.position - transform.position;
            GameObject ball = Instantiate(snowBallPrefab, transform.position, Quaternion.identity);
            SnowBall sb = ball.GetComponent<SnowBall>();
            sb.damage = 1; // a SnowBall 2-t sebez, a hóemberé 1-et
            sb.Launch(dir, false);
            throwTimer = throwInterval;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Debug.Log("Az enemy legyőzve");
            GameManager.Instance.EllensegLegyozve();
            Destroy(gameObject);
        }
    }
}
