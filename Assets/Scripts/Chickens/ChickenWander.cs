using UnityEngine;

// Makes a chicken walk to random spots inside the farm, resting between walks.
public class ChickenWander : MonoBehaviour
{
    public float speed = 1.5f;                              // units per second
    public Vector2 areaMin = new Vector2(-4.8f, -0.6f);     // bottom-left of the wander area
    public Vector2 areaMax = new Vector2(4.8f, 4.4f);       // top-right of the wander area
    public float minRest = 1f;                              // shortest rest, in seconds
    public float maxRest = 3f;                              // longest rest, in seconds

    Vector2 target;          // where the chicken is walking to
    float restTimer;         // seconds of rest left
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        PickNewTarget();
    }

    void Update()
    {
        // Resting? Count down and do nothing else this frame
        if (restTimer > 0)
        {
            restTimer -= Time.deltaTime;
            return;
        }

        // Walk a little towards the target
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // Arrived? Rest, then choose somewhere new
        if (Vector2.Distance(transform.position, target) < 0.01f)
        {
            restTimer = Random.Range(minRest, maxRest);
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        target = new Vector2(Random.Range(areaMin.x, areaMax.x),
                             Random.Range(areaMin.y, areaMax.y));

        // The sprite faces right. Flip it when the target is to the left.
        sr.flipX = target.x < transform.position.x;
    }
}
