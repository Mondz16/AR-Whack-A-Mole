using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valari.WhackAMole.Manager
{
    public class FXPool : MonoBehaviour
    {
        
        [SerializeField] private ParticleSystem moleFXPrefab;
        [SerializeField] private ParticleSystem bombFXPrefab;
        [SerializeField] private int prewarmMoleCount = 8;
        [SerializeField] private int prewarmBombCount = 4;
        private readonly Queue<ParticleSystem> molePool = new();
        private readonly Queue<ParticleSystem> bombPool = new();
        
        public static FXPool _instance;
        public static FXPool Instance => _instance;

        private void Awake()
        {
            if (_instance != null && _instance != this){
                Destroy(gameObject);
                return;
            }

            _instance = this;

            // Prewarm pools to avoid spikes during first plays
            PrewarmPool(moleFXPrefab, molePool, prewarmMoleCount);
            PrewarmPool(bombFXPrefab, bombPool, prewarmBombCount);
        }

        public ParticleSystem Get(Vector3 pos, Quaternion rot)
        {
            return GetMoleFX(pos, rot);
        }

        public ParticleSystem GetMoleFX(Vector3 pos, Quaternion rot)
        {
            var ps = molePool.Count > 0 ? molePool.Dequeue() : Instantiate(moleFXPrefab, transform);
            ps.transform.SetPositionAndRotation(pos, rot);
            ps.gameObject.SetActive(true);
            ps.Play();
            StartCoroutine(ReturnMoleWhenDone(ps));
            return ps;
        }

        public ParticleSystem GetBombFX(Vector3 pos, Quaternion rot)
        {
            var ps = bombPool.Count > 0 ? bombPool.Dequeue() : Instantiate(bombFXPrefab, transform);
            ps.transform.SetPositionAndRotation(pos, rot);
            ps.gameObject.SetActive(true);
            ps.Play();
            StartCoroutine(ReturnBombWhenDone(ps));
            return ps;
        }

        private void PrewarmPool(ParticleSystem prefab, Queue<ParticleSystem> pool, int count)
        {
            if (prefab == null || count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                var ps = Instantiate(prefab, transform);
                ps.gameObject.SetActive(false);
                pool.Enqueue(ps);
            }
        }

        private static readonly WaitForSeconds PoolCheckInterval = new WaitForSeconds(0.08f);

        private IEnumerator ReturnMoleWhenDone(ParticleSystem ps)
        {
            while (ps != null && ps.IsAlive(true))
                yield return PoolCheckInterval;
            if (ps != null)
            {
                ps.gameObject.SetActive(false);
                molePool.Enqueue(ps);
            }
        }

        private IEnumerator ReturnBombWhenDone(ParticleSystem ps)
        {
            while (ps != null && ps.IsAlive(true))
                yield return PoolCheckInterval;
            if (ps != null)
            {
                ps.gameObject.SetActive(false);
                bombPool.Enqueue(ps);
            }
        }
    }
}