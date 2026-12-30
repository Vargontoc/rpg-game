using UnityEngine;

namespace GameCore.HUD
{
    public class ReplicatorHudFollower : MonoBehaviour
    {
        [SerializeField] private Transform replicatorView;
        [SerializeField] private Vector3 offset = new(0, 2.5f, 0);
        [SerializeField] private Camera targetCamera;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if(replicatorView == null) return;

            transform.position = replicatorView.position + offset;
            if(targetCamera != null)
            {
                transform.rotation = targetCamera.transform.rotation;
            }
            
        }
    }
}   