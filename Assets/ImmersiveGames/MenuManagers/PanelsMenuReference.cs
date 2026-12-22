using System;

using UnityEngine;

namespace ImmersiveGames.MenuManagers
{
    [Serializable]
    public struct PanelsMenuReference
    {
        public GameObject menuGameObject;
        public GameObject firstSelect;
        public float startTimelineAnimation;
        public Unity.Cinemachine.CinemachineVirtualCameraBase virtualCameraBase;
    }
}