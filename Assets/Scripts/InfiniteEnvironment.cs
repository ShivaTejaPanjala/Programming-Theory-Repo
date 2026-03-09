using UnityEngine;

public class InfiniteEnvironment : MonoBehaviour
{
    public Transform player;

    public float roadLength = 20f;
    public float mountainScrollSpeed = 0.3f;
    public float skyScrollSpeed = 0.1f;

    private Transform[] children;

    void Start()
    {
        children = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i);
        }

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void LateUpdate()
    {
        if (player == null) return;

        for (int i = 0; i < children.Length; i++)
        {
            Transform tile = children[i];

            if (tile.position.z + roadLength < player.position.z)
            {
                tile.position += Vector3.forward * roadLength * children.Length;
            }

            if (i == 1)
                tile.position += Vector3.back * mountainScrollSpeed * Time.deltaTime;

            if (i >= 2)
                tile.position += Vector3.back * skyScrollSpeed * Time.deltaTime;
        }
    }
}