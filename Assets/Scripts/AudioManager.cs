using System;
using UnityEngine;
using System.Collections;
using Valari.WhackAMole.Manager;

namespace Valari.WhackAMole.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance => _instance;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Background Music")]
        [SerializeField] private AudioClip preGameBGM;
        [SerializeField] private AudioClip playingBGM;
        [Range(0f, 1f)]
        [SerializeField] private float bgmVolume = 0.7f;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip whackSFX;
        [SerializeField] private AudioClip bombSFX;
        [SerializeField] private AudioClip multiplierIncreaseSFX;
        [SerializeField] private AudioClip buttonSFX;
        [SerializeField] private AudioClip gameOverSFX;
        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 0.8f;

        [Header("SFX Pitch Settings")]
        [Tooltip("Random pitch range for whack SFX.")]
        [SerializeField] [Range(0.5f, 2f)] private float whackPitchMin = 0.9f;
        [SerializeField] [Range(0.5f, 2f)] private float whackPitchMax = 1.1f;
        [Tooltip("Starting pitch when multiplier SFX plays.")]
        [SerializeField] [Range(0.5f, 3f)] private float multiplierPitchStart = 1.0f;
        [Tooltip("Ending pitch reached over the ramp time during multiplier SFX.")]
        [SerializeField] [Range(0.5f, 3f)] private float multiplierPitchEnd = 1.4f;
        [Tooltip("How long it takes to reach the target pitch for multiplier SFX.")]
        [SerializeField] private float multiplierPitchRampTime = 0.5f;

        [Header("Audio Settings")]
        [SerializeField] private bool muteBGM = false;
        [SerializeField] private bool muteSFX = false;
        [SerializeField] private float fadeTime = 1f;

        [Header("Pooling")]
        [SerializeField] private int pooledTempSfxSources = 4;
        private AudioSource[] tempSfxPool;
        private bool[] tempInUse;
        private int tempIndex;

        private void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize audio sources if not assigned
            InitializeAudioSources();

            // Initialize SFX temp pool to avoid Add/Destroy spikes
            InitializeTempSfxPool();
        }

        private void Start()
        {
            // Subscribe to game state events
            GameManager.OnPreGame += PlayPreGameBGM;
            GameManager.OnGameStart += PlayPlayingBGM;
            GameManager.OnGameEnd += OnGameEnds;
            GameManager.OnGamePause += OnGamePause;

            // Start with pre-game BGM
            PlayPreGameBGM();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            GameManager.OnPreGame -= PlayPreGameBGM;
            GameManager.OnGameStart -= PlayPlayingBGM;
            GameManager.OnGameEnd -= OnGameEnds;
            GameManager.OnGamePause -= OnGamePause;
        }

        private void OnGameEnds()
        {
            PlayGameOverSFX();
            PlayPreGameBGM();
        }

        private void InitializeAudioSources()
        {
            // Create BGM audio source if not assigned
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
                bgmSource.volume = bgmVolume;
            }

            // Create SFX audio source if not assigned
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.volume = sfxVolume;
            }
        }

        private void InitializeTempSfxPool()
        {
            int size = Mathf.Max(1, pooledTempSfxSources);
            tempSfxPool = new AudioSource[size];
            tempInUse = new bool[size];
            tempIndex = 0;
            for (int i = 0; i < size; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.loop = false;
                src.playOnAwake = false;
                src.volume = sfxVolume;
                tempSfxPool[i] = src;
                tempInUse[i] = false;
            }
        }

        #region BGM Methods

        public void PlayPreGameBGM()
        {
            if (muteBGM || preGameBGM == null) return;
            
            if (bgmSource.clip != preGameBGM)
            {
                StartCoroutine(FadeToNewClip(preGameBGM));
            }
        }

        public void PlayPlayingBGM()
        {
            if (muteBGM || playingBGM == null) return;
            
            if (bgmSource.clip != playingBGM)
            {
                StartCoroutine(FadeToNewClip(playingBGM));
            }
        }

        public void StopBGM()
        {
            if (bgmSource.isPlaying)
            {
                StartCoroutine(FadeOut());
            }
        }

        public void PauseBGM()
        {
            if (bgmSource.isPlaying)
            {
                bgmSource.Pause();
            }
        }

        public void ResumeBGM()
        {
            if (!bgmSource.isPlaying)
            {
                bgmSource.UnPause();
            }
        }

        #endregion

        #region SFX Methods

        public void PlayWhackSFX()
        {
            if (muteSFX || whackSFX == null) return;
            PlayOneShotWithRandomPitchPooled(whackSFX, whackPitchMin, whackPitchMax);
        }

        public void PlayBombSFX()
        {
            PlaySFX(bombSFX);
        }

        public void PlayGameOverSFX()
        {
            PlaySFX(gameOverSFX);
        }

        public void PlayMultiplierIncreaseSFX()
        {
            if (muteSFX || multiplierIncreaseSFX == null) return;
            StartCoroutine(PlayOneShotWithPitchRampPooled(multiplierIncreaseSFX, multiplierPitchStart, multiplierPitchEnd, multiplierPitchRampTime));
        }

        public void PlayButtonSFX()
        {
            PlaySFX(buttonSFX);
        }

        public void PlaySFX(AudioClip clip)
        {
            if (muteSFX || clip == null) return;
            
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        #endregion

        #region Audio Settings

        public void SetBGMVolume(float volume)
        {
            bgmVolume = Mathf.Clamp01(volume);
            if (bgmSource != null)
            {
                bgmSource.volume = bgmVolume;
            }
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }

        public void ToggleBGM()
        {
            muteBGM = !muteBGM;
            if (muteBGM)
            {
                StopBGM();
            }
            else
            {
                // Resume appropriate BGM based on game state
                if (GameManager.Instance != null)
                {
                    switch (GameManager.Instance.State)
                    {
                        case Valari.WhackAMole.Enum.GameState.PreGame:
                            PlayPreGameBGM();
                            break;
                        case Valari.WhackAMole.Enum.GameState.Playing:
                            PlayPlayingBGM();
                            break;
                    }
                }
            }
        }

        public void ToggleSFX()
        {
            muteSFX = !muteSFX;
        }

        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = Mathf.Clamp01(volume);
        }

        #endregion

        #region Coroutines

        private IEnumerator FadeToNewClip(AudioClip newClip)
        {
            // Fade out current clip
            if (bgmSource.isPlaying)
            {
                yield return StartCoroutine(FadeOut());
            }

            // Change clip and fade in
            bgmSource.clip = newClip;
            bgmSource.volume = 0f;
            bgmSource.Play();

            float startVolume = 0f;
            float targetVolume = muteBGM ? 0f : bgmVolume;
            float elapsedTime = 0f;

            while (elapsedTime < fadeTime)
            {
                elapsedTime += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / fadeTime);
                yield return null;
            }

            bgmSource.volume = targetVolume;
        }

        private IEnumerator FadeOut()
        {
            float startVolume = bgmSource.volume;
            float elapsedTime = 0f;

            while (elapsedTime < fadeTime)
            {
                elapsedTime += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / fadeTime);
                yield return null;
            }

            bgmSource.Stop();
            bgmSource.volume = startVolume;
        }

        private void PlayOneShotWithRandomPitchPooled(AudioClip clip, float pitchMin, float pitchMax)
        {
            var src = GetAvailableTempSfxSource();
            if (src == null) { sfxSource.PlayOneShot(clip, sfxVolume); return; }
            src.volume = sfxVolume;
            src.clip = clip;
            src.pitch = Mathf.Clamp(UnityEngine.Random.Range(pitchMin, pitchMax), 0.5f, 3f);
            src.Play();
            StartCoroutine(ReturnTempWhenDone(src));
        }

        private IEnumerator PlayOneShotWithPitchRampPooled(AudioClip clip, float startPitch, float endPitch, float rampTime)
        {
            var tempSource = GetAvailableTempSfxSource();
            if (tempSource == null) { sfxSource.PlayOneShot(clip, sfxVolume); yield break; }
            tempSource.loop = false;
            tempSource.playOnAwake = false;
            tempSource.volume = sfxVolume;
            tempSource.clip = clip;
            tempSource.pitch = Mathf.Clamp(startPitch, 0.5f, 3f);
            tempSource.Play();

            // Ramp pitch over time while the clip is playing
            float elapsed = 0f;
            float clampedEnd = Mathf.Clamp(endPitch, 0.5f, 3f);
            float clampedRamp = Mathf.Max(0.0001f, rampTime);
            while (tempSource != null && tempSource.isPlaying && elapsed < clampedRamp)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / clampedRamp);
                tempSource.pitch = Mathf.Lerp(tempSource.pitch, clampedEnd, t);
                yield return null;
            }

            // Ensure final pitch is reached (if still playing)
            if (tempSource != null && tempSource.isPlaying)
            {
                tempSource.pitch = clampedEnd;
            }

            // Wait until clip ends, then clean up
            while (tempSource != null && tempSource.isPlaying)
            {
                yield return null;
            }
            if (tempSource != null)
            {
                StartCoroutine(ReturnTempWhenDone(tempSource));
            }
        }

        private AudioSource GetAvailableTempSfxSource()
        {
            if (tempSfxPool == null || tempSfxPool.Length == 0) return null;
            for (int i = 0; i < tempSfxPool.Length; i++)
            {
                int idx = (tempIndex + i) % tempSfxPool.Length;
                if (!tempInUse[idx])
                {
                    tempInUse[idx] = true;
                    tempIndex = (idx + 1) % tempSfxPool.Length;
                    return tempSfxPool[idx];
                }
            }
            // Fallback: reuse next in rotation
            int fallback = tempIndex % tempSfxPool.Length;
            tempInUse[fallback] = true;
            tempIndex = (fallback + 1) % tempSfxPool.Length;
            return tempSfxPool[fallback];
        }

        private IEnumerator ReturnTempWhenDone(AudioSource src)
        {
            while (src != null && src.isPlaying)
            {
                yield return null;
            }
            if (src == null) yield break;
            // mark as free
            for (int i = 0; i < tempSfxPool.Length; i++)
            {
                if (tempSfxPool[i] == src)
                {
                    tempInUse[i] = false;
                    break;
                }
            }
        }

        #endregion

        #region Event Handlers

        private void OnGamePause(bool isPaused)
        {
            if (isPaused)
            {
                PauseBGM();
            }
            else
            {
                ResumeBGM();
            }
        }

        #endregion

        #region Public Properties

        public bool IsBGMMuted => muteBGM;
        public bool IsSFXMuted => muteSFX;
        public float BGMVolume => bgmVolume;
        public float SFXVolume => sfxVolume;

        #endregion
    }
}

