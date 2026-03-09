using UnityEngine;

public class Vehicle : MonoBehaviour
{
    [Header("Vehicle Stats")]
    public float speed = 5f;
    public float health = 100f;

    protected Rigidbody rb;

    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void Move()
    {
        if (rb != null)
        {
            Vector3 velocity = transform.forward * speed;
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        }
        else
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);
        }
    }
}