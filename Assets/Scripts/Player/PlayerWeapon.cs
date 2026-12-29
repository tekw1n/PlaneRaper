using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

namespace PlaneRaper
{
    // GDD 2.2: fires automatically while the pointer is down, no fire button.
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] GameBalanceSO balance;
        [SerializeField] Bullet bulletPrefab;
        [SerializeField] FeverController fever;
        [SerializeField] TimeController time;
        [SerializeField] WorldSpeed speed;
        [SerializeField] Sprite bulletSprite;
        [SerializeField] Sprite feverBulletSprite;

        ObjectPool<Bullet> pool;
        Camera cam;
        float nextFireTime;

        public event Action Fired;

        void Awake()
        {
            cam = Camera.main;
            pool = new ObjectPool<Bullet>(
                () => Instantiate(bulletPrefab),
                bullet => bullet.gameObject.SetActive(true),
                bullet => bullet.gameObject.SetActive(false),
                bullet => Destroy(bullet.gameObject),
                defaultCapacity: 32, maxSize: 128);
        }

        void Update()
        {
            var pointer = Pointer.current;
            if (time.IsPaused || pointer == null || !pointer.press.isPressed || Time.time < nextFireTime) return;

            // During a burst the interval counts from the due time, not from this frame, so the shots do not fall behind the beat.
            float interval = balance.fireIntervalSeconds / ((fever.IsActive ? balance.feverFireRateMultiplier : 1f) * speed.Tempo);
            nextFireTime = (Time.time - nextFireTime <= Time.deltaTime ? nextFireTime : Time.time) + interval;
            float maxY = cam.transform.position.y + cam.orthographicSize; // the top edge, so enemies cannot die before they are visible
            pool.Get().Launch(fever.IsActive ? feverBulletSprite : bulletSprite, transform.position, balance.bulletSpeed, balance.bulletDamage, maxY, pool.Release);
            Fired?.Invoke();
        }
    }
}
