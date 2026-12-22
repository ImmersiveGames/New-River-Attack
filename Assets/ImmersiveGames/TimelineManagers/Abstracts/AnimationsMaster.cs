
using NewRiverAttack.GamePlayManagers;
using UnityEngine;
using UnityEngine.Playables;

namespace ImmersiveGames.TimelineManagers.Abstracts
{
    public abstract class AnimationsMaster : MonoBehaviour
    {
        private PlayableDirector _playableDirector;
        protected GamePlayManager GamePlayManagerRef;
        protected PlayersManager PlayersManagerRef;
        protected TimelineManager TimelineManagerRef;
        protected Unity.Cinemachine.CinemachineVirtualCamera VirtualCamera;
        
        protected virtual void SetInitialReferences()
        {
            GamePlayManagerRef = GamePlayManager.Instance;
            PlayersManagerRef = PlayersManager.Instance;
            _playableDirector = GetComponent<PlayableDirector>();
            _playableDirector.gameObject.SetActive(true);
            TimelineManagerRef = new TimelineManager(_playableDirector);
            VirtualCamera = GetComponentInChildren<Unity.Cinemachine.CinemachineVirtualCamera>();
        }
        protected void PlayTimeline()
        {
            TimelineManagerRef.PlayAnimation(0);
        }
        public void DownPriority()
        {
            VirtualCamera.Priority = 9;
        }
    }
}