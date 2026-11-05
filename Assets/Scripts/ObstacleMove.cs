using System;
using System.Collections;
using UnityEngine;

public class ObstacleMove : MonoBehaviour
{
    [SerializeField] private bool horizontal = true;
    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 2f;

    private Vector3 startPosition;
    private Vector3 direction;
    private float movement;
    

    private bool isMove = false;
    public static Action<bool> ShapeSelectedObsMoveEvent = delegate { };
    private void Awake()
    {
        startPosition = transform.position;
        ShapeSelectedObsMoveEvent += MovementStatus;
    }
    private void OnEnable()
    {
        Movve();
        float time = UnityEngine.Random.Range(0f, 3.5f);
        Invoke(nameof(ChangeMovement), time);
    }
    private void OnDestroy()
    {
        ShapeSelectedObsMoveEvent -= MovementStatus;
    }
    private void OnDisable()
    {
        isMove = false;
    }

    private void Update()
    {
        if (isMove)
        {
            movement += speed * Time.deltaTime;
        float offset = Mathf.PingPong(movement, distance * 2f) - distance;
        if (horizontal)
        {
            transform.position = startPosition + direction * offset;
        }
        else
        {
            transform.position = startPosition + direction * offset;
        }
        }
    }

    private void Movve() 
    {
        movement += speed * Time.deltaTime;
        float offset = Mathf.PingPong(movement, distance * 2f) - distance;
        int rand = UnityEngine.Random.Range(0, 2);
        if (horizontal)
        {
            direction = Vector3.right;
            if(rand == 1)
            {
                direction = Vector3.left;
            }
            transform.position = startPosition + direction * offset;
        }
        else
        {
            direction = Vector3.up;
            if (rand == 1)
            {
                direction = Vector3.down;
            }
            transform.position = startPosition + direction * offset;
        }

    }
    private void ChangeMovement()
    {
        MovementStatus(true);
    }
    private void MovementStatus(bool status)
    {
        isMove = status;
    }
}
