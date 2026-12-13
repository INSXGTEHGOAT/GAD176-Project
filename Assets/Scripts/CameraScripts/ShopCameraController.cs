using Unity.Cinemachine;
using UnityEngine;

namespace Inheritance
{
    public class ShopCameraController : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera playerCamera;        // drag PlayerFollowCamera here
        [SerializeField] private CinemachineCamera firstPersonCamera;   // drag ShopFirstPersonCamera here

        // NEW: these three variables go at the top, with the other variables
        private CinemachineThirdPersonFollow follow;
        private float normalDistance;
        private float targetDistance;

        void OnEnable()
        {
            CameraEvents.OnShopkeeperFocus += HandleFocus;
            CameraEvents.OnShopPanelToggled += HandlePanel;
        }

        void OnDisable()
        {
            CameraEvents.OnShopkeeperFocus -= HandleFocus;
            CameraEvents.OnShopPanelToggled -= HandlePanel;
        }

        // REPLACES the old Start
        void Start()
        {
            follow = playerCamera.GetComponent<CinemachineThirdPersonFollow>();
            normalDistance = follow.CameraDistance;
            targetDistance = normalDistance;

            firstPersonCamera.Priority.Enabled = true;
            firstPersonCamera.Priority.Value = 0;
        }

        // REPLACES the old Update
        void Update()
        {
            follow.CameraDistance = Mathf.Lerp(follow.CameraDistance, targetDistance, Time.deltaTime * 5f);
        }

        // REPLACES the old HandleFocus
        void HandleFocus(bool focus)
        {
            if (focus)
            {
                targetDistance = 1.5f;          // camera moves closer
            }
            else
            {
                targetDistance = normalDistance;
            }
        }

        // UNCHANGED
        void HandlePanel(bool isOpen)
        {
            if (isOpen)
            {
                firstPersonCamera.Priority.Value = 60;
            }
            else
            {
                firstPersonCamera.Priority.Value = 0;
            }
        }
    }
}
