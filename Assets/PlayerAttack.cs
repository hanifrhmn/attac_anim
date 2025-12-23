using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public Transform enemy;
    public float moveSpeed = 3f;
    public float attackDistance = 1.5f;
    public int attackDamage = 20;

    private Vector3 startPosition;
    private Animator animator;
    private bool isAttacking = false;
    private EnemyHealth enemyHealth;

    void Start()
    {
        startPosition = transform.position;
        animator = GetComponent<Animator>();
        enemyHealth = enemy.GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
        {
            PlayerTargeting targeting = GetComponent<PlayerTargeting>();
            if (targeting != null && targeting.currentTarget != null)
            {
                enemy = targeting.currentTarget.transform;
                enemyHealth = targeting.currentTarget;

                StartCoroutine(AttackRoutine());
            }
        }
    }




    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        Debug.Log("Attack started!");

        // 1️⃣ Run toward enemy
        animator.Play("Run"); // <-- make sure exact name
        while (Vector3.Distance(transform.position, enemy.position) > attackDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemy.position, moveSpeed * Time.deltaTime);
            yield return null;
        }

        // 2️⃣ Attack
        animator.Play("Attack1"); // <-- use your exact attack state name
        yield return new WaitForSeconds(1f); // match attack animation length

        // 3️⃣ Deal damage
        if (enemyHealth != null)
            enemyHealth.TakeDamage(attackDamage);

        
        animator.Play("Idle");
        yield return new WaitForSeconds(0f);

        // 4️⃣ Jump back
        animator.Play("Jump");  // or whatever your jump animation is named
        Vector3 jumpTarget = startPosition;
        float jumpTime = 0.5f; // how long the jump lasts
        float elapsed = 0f;

        Vector3 startPos = transform.position;

        while (elapsed < jumpTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / jumpTime;
            // Simulate jump arc
            float height = Mathf.Sin(t * Mathf.PI) * 1.5f;
            transform.position = Vector3.Lerp(startPos, jumpTarget, t) + Vector3.up * height;
            yield return null;
        }

        // 5️⃣ Land
        animator.Play("Land");  // your landing animation name
        yield return new WaitForSeconds(0.5f);

        // 6️⃣ Idle
        animator.Play("Idle");
        transform.position = startPosition;
        isAttacking = false;
    }

}
