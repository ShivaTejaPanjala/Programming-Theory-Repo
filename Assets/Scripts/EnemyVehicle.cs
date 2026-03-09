using UnityEngine;

public class EnemyVehicle : Vehicle
{
    public enum EnemyType { Slow, Fast, Variable, Pulse }
    public EnemyType enemyType = EnemyType.Slow;

    private float laneX;
    private float moveSpeed;

    void Start()
    {
        laneX = transform.position.x;

        if (enemyType == EnemyType.Slow)
            Speed = speed * 0.8f;
        else if (enemyType == EnemyType.Fast)
            Speed = speed * 1.6f;
        else if (enemyType == EnemyType.Variable)
            Speed = speed;
        else if (enemyType == EnemyType.Pulse)
            Speed = speed * 1.2f;
    }

    void Update()
    {
        moveSpeed = Speed;

        if (enemyType == EnemyType.Variable)
            moveSpeed = Speed + Mathf.Sin(Time.time * 2f) * 1.5f;

        if (enemyType == EnemyType.Pulse)
            moveSpeed = Speed * (1f + Mathf.Sin(Time.time * 3f) * 0.3f);

        Move();

        if (transform.position.z < -20f)
            Destroy(gameObject);
    }

    public override void Move()
    {
        transform.position += Vector3.back * moveSpeed * Time.deltaTime;

        Vector3 pos = transform.position;
        pos.x = laneX;
        transform.position = pos;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy hit player");
        }
    }
}