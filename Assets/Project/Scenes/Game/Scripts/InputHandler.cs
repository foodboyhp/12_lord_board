using UnityEngine;
using System;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public enum SwipeDirection { None, Up, Down, Left, Right }

public class InputHandler : Singleton<InputHandler>
{
    public event Action<SwipeDirection> OnSwipe;

    public bool HasSwapped { get; private set; }

    [SerializeField] private float swipeThreshold = 50f;

    private Vector2 startTouchPos;
    private bool inputEnabled;

    public void EnableInput()
    {
        inputEnabled = true;
        HasSwapped = false;
    }

    public void DisableInput()
    {
        inputEnabled = false;
    }

    private void Update()
    {
        if (!inputEnabled)
            return;

#if UNITY_EDITOR
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startTouchPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
            ProcessSwipe(Input.mousePosition);
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
            startTouchPos = touch.position;

        if (touch.phase == TouchPhase.Ended)
            ProcessSwipe(touch.position);
    }

    private void ProcessSwipe(Vector2 endPos)
    {
        Vector2 delta = endPos - startTouchPos;

        if (delta.magnitude < swipeThreshold)
            return;

        SwipeDirection direction = GetSwipeDirection(delta);
        if (direction == SwipeDirection.None)
            return;

        OnSwipe?.Invoke(direction);
        HasSwapped = true;
    }

    private SwipeDirection GetSwipeDirection(Vector2 delta)
    {
        bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);

        if (horizontal)
            return delta.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
        else
            return delta.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
    }
}
