using Unity.Cinemachine;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    void Start()
    {
        Transform player;
        player = GameSession.Instance.Player.transform;

        CinemachineCamera cinemachineCamera;
        cinemachineCamera = GetComponent<CinemachineCamera>();

        cinemachineCamera.Target.TrackingTarget = player;
    }

    
}
