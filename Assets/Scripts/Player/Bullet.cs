using System;
using UnityEngine;

namespace PlaneRaper
{
    // Straight upward bullet. Hands itself back to its pool once it leaves the top of the screen.
    public class Bullet : MonoBehaviour
    {
        float speed;
        float maxY;
        Action<Bullet> release;

        public void Launch(Vector3 position, float speed, float maxY, Action<Bullet> release)
        {
            transform.position = position;
            this.speed = speed;
            this.maxY = maxY;
            this.release = release;
        }

        void Update()
        {
            transform.position += Vector3.up * (speed * Time.deltaTime);
            if (transform.position.y > maxY) release(this);
        }
    }
}
