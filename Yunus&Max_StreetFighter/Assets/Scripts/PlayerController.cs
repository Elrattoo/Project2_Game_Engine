using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rigidbody;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Image healthbar;

    [Header("Animator")]
    [SerializeField] Animator animator;
    [SerializeField] int combo;

    [Header("Player Stats")]
    [SerializeField] float moveSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] bool isGrounded;

    private InputAction move;
    private InputAction attack;
    private String playerName;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        move = playerInput.actions.FindAction("Move");
        attack = playerInput.actions.FindAction("Attack");
        moveSpeed = 4f;
        jumpForce = 2f;
        playerName = transform.root.gameObject.name;

        attack.performed += punch;
    }

    private void Update()
    {
        //Player Movement
        Vector2 input = move.ReadValue<Vector2>();
        rigidbody.gravityScale = 1f;
        rigidbody.transform.position += new Vector3(input.x, 0f, 0f) * moveSpeed * Time.deltaTime;

        //GroundCheck = Player on the ground
        RaycastHit2D groundCheck = Physics2D.Raycast(transform.position, -Vector2.up, 0.6f, groundLayer);

        if (groundCheck)
        {
            isGrounded = true;
        }

        //If Grounded able to Jump
        if (input.y > 0f && isGrounded == true)
        {
            isGrounded = false;
            rigidbody.AddForce(Vector2.up * jumpForce);
            rigidbody.gravityScale = 0f;
        }
    }

    void punch(InputAction.CallbackContext context)
    {
        //if (playerInput.actions["Attack"].triggered)
        //{
        //    Debug.Log(playerName + " attacks!");
        //}
        combo++;
        animator.SetInteger("Punch", combo);
        //if(combo >= 3)
        //{
        //}
        StartCoroutine(resetCombo());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Attack")
        {
            Debug.Log("Punched");
            animator.Play("Hit");
            StartCoroutine(resetAnimator());
            healthbar.fillAmount -= 0.5f;
        }
    }

    IEnumerator resetAnimator()
    {
        yield return new WaitForSeconds(0.5f);
        animator.Play("Idle");
    }

    IEnumerator resetCombo()
    {
        yield return new WaitForSeconds(1f);
        combo = 0;
        animator.SetInteger("Punch", 0);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawRay(transform.position, -Vector2.up * 0.6f);
    }

}
