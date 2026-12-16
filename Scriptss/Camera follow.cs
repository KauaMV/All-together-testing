using UnityEditor.Timeline.Actions;
using UnityEngine;

public class Camerafollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    private void Update()
    {
       Vector3 position = transform.position;
        
        position.x = player.position.x;
        position.y = player.position.y;
        transform.position = position;
    }
}
