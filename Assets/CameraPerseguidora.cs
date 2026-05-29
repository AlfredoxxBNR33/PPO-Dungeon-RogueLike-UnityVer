using UnityEngine;

public class CameraSeguidora : MonoBehaviour
{
    public Transform alvo;

    void LateUpdate()
    {
        if (alvo != null)
        {
            transform.position = new Vector3(alvo.position.x, alvo.position.y, -10f);
        }
    }
}