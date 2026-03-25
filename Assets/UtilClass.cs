using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class UtilClass
{
    public static Vector3 GetMouseWorldPosition()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            return GetMouseWorldPositionWithZ(mouseScreenPos, Camera.main);
        }
        return Vector3.zero;
    }

    public static Vector3 GetMouseWorldPositionWithZ(Vector3 screenPosition, Camera worldCamera)
    {
        Vector3 worldPosition = worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -worldCamera.transform.position.z));
        worldPosition.z = 0f;
        return worldPosition;
    }
}
