
using UnityEngine;

namespace ImmersiveGames.CameraManagers
{
    [RequireComponent(typeof(Unity.Cinemachine.CinemachineVirtualCamera))]
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }
        
        private Unity.Cinemachine.CinemachineVirtualCamera _virtualCamera;
        private Unity.Cinemachine.CinemachineBasicMultiChannelPerlin _cineMachineBasicMultiChannelPerlin;
        
        private float _shakeTimer;
        private float _shakeTimerTotal;
        private float _startingIntensity;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            _virtualCamera = GetComponent<Unity.Cinemachine.CinemachineVirtualCamera>();
            _cineMachineBasicMultiChannelPerlin = _virtualCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachineBasicMultiChannelPerlin>();
        }

        private void Update()
        {
            ShakeTimer();
        }

        public void ShakeCamera(float intensity, float time)
        {
            _cineMachineBasicMultiChannelPerlin.AmplitudeGain = intensity;
            _startingIntensity = intensity;
            
            _shakeTimerTotal = time;
            _shakeTimer = time;
        }

        private void ShakeTimer()
        {
            if (_shakeTimer > 0)
            {
                //Debug.Log($"Timer: {_shakeTimer}");
                _shakeTimer -= Time.deltaTime;
                _cineMachineBasicMultiChannelPerlin.AmplitudeGain =
                    Mathf.Lerp(_startingIntensity, 0f, 1 - (_shakeTimer / _shakeTimerTotal));
            }
            else
            {
                _cineMachineBasicMultiChannelPerlin.AmplitudeGain = 0f;
            }
        }

        public void StopShake()
        {
            _cineMachineBasicMultiChannelPerlin.AmplitudeGain = 0f;
        }
    }
}
