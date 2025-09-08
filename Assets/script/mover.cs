using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mover : MonoBehaviour
{
    private Vector2 startTouchPos;
    private Vector2 endTouchPos;

    private int currentLane = 1; // 0: trái, 1: gi?a, 2: ph?i
    private readonly float laneOffset = 1.5f; // Kho?ng cách gi?a các lane
    private readonly float moveDuration = 0.1f;

    private bool isMoving = false;

    void Update()
    {
        HandleSwipe();
    }

    void HandleSwipe()
    {
        if (Input.touchCount > 0 && !isMoving)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    startTouchPos = touch.position;
                    break;

                case TouchPhase.Ended:
                    endTouchPos = touch.position;
                    Vector2 swipeDelta = endTouchPos - startTouchPos;

                    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y) && Mathf.Abs(swipeDelta.x) > 50)
                    {
                        if (swipeDelta.x > 0)
                            MoveRight();
                        else
                            MoveLeft();
                    }
                    break;
            }
        }
    }

    void MoveLeft()
    {
        if (currentLane > 0)
        {
            currentLane--;
            StartCoroutine(MoveToLane());
        }
    }

    void MoveRight()
    {
        if (currentLane < 2)
        {
            currentLane++;
            StartCoroutine(MoveToLane());
        }
    }

    IEnumerator MoveToLane()
    {
        isMoving = true;

        Vector3 startPos = transform.position;
        Vector3 targetPos = new Vector3((currentLane - 1) * laneOffset, startPos.y, startPos.z);

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }
}