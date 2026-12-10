using System.Collections;
using System.Collections.Generic;
using Unity.FPS.AI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Attach to the Player. Press F to freeze nearby enemies.
public class FreezeAbility : MonoBehaviour
{
    [Tooltip("Enemies within this distance of the player are frozen")]
    public float FreezeRadius = 15f;

    [Tooltip("How long enemies stay frozen, in seconds")]
    public float FreezeDuration = 4f;

    [Tooltip("Seconds before the ability can be used again")]
    public float Cooldown = 8f;

    [Tooltip("UI image (Image Type: Filled) that shows when the ability is ready")]
    public UnityEngine.UI.Image ReadyIcon;

    float m_NextUseTime;
    readonly HashSet<EnemyController> m_Frozen = new HashSet<EnemyController>();

    void Update()
    {
        // Empty right after use, then refills until the ability is ready
        if (ReadyIcon != null)
        {
            float remaining = Mathf.Max(0f, m_NextUseTime - Time.time);
            ReadyIcon.fillAmount = Cooldown > 0f ? 1f - Mathf.Clamp01(remaining / Cooldown) : 1f;
        }

        if (Keyboard.current == null || !Keyboard.current.fKey.wasPressedThisFrame)
            return;

        if (Time.time >= m_NextUseTime)
        {
            m_NextUseTime = Time.time + Cooldown;
            FreezeNearbyEnemies();
        }
    }

    void FreezeNearbyEnemies()
    {
        foreach (Collider hit in Physics.OverlapSphere(transform.position, FreezeRadius))
        {
            EnemyController enemy = hit.GetComponentInParent<EnemyController>();

            // Add returns false if this enemy is already frozen
            if (enemy != null && m_Frozen.Add(enemy))
                StartCoroutine(Freeze(enemy));
        }
    }

    IEnumerator Freeze(EnemyController enemy)
    {
        SetFrozen(enemy, true);
        yield return new WaitForSeconds(FreezeDuration);

        // The enemy may have been killed while frozen
        if (enemy != null)
            SetFrozen(enemy, false);

        m_Frozen.Remove(enemy);
    }

    void SetFrozen(EnemyController enemy, bool frozen)
    {
        // Stop the AI (detection, movement decisions and attacks)
        enemy.enabled = !frozen;

        EnemyMobile mobile = enemy.GetComponent<EnemyMobile>();
        if (mobile != null) mobile.enabled = !frozen;

        EnemyTurret turret = enemy.GetComponent<EnemyTurret>();
        if (turret != null) turret.enabled = !frozen;

        // Stop any movement already in progress
        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = frozen;
            if (frozen) agent.velocity = Vector3.zero;
        }

        // Pause animations
        foreach (Animator animator in enemy.GetComponentsInChildren<Animator>())
            animator.speed = frozen ? 0f : 1f;
    }

    // Shows the freeze range in the Scene view when the Player is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, FreezeRadius);
    }
}