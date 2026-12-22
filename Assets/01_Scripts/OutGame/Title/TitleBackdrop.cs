using System;
using UnityEngine;

namespace OneMoreHit.Title
{
    [DisallowMultipleComponent]
    public sealed class TitleBackdrop : MonoBehaviour
    {
        public enum Motion { Loop, Drift, Leaf, SmallLeaf, Twinkle }
        [Serializable]
        public sealed class Layer
        {
            public SpriteRenderer target;
            public Sprite[] frames;
            public Motion motion;
            public Vector2 topLeft;
            [Min(0)] public float cycleSeconds;
            [Range(0, 1)] public float startPhase;
            [Range(0, 1)] public float opacity = 1;
        }

        public Camera targetCamera;
        [Tooltip("Keep this root at scene level. Cover crops the edges on other aspect ratios.")]
        public bool followCamera = true;
        public bool cover = true;
        [Min(0.1f)] public float cameraDistance = 10f;
        [Min(0)] public float speed = 1f;
        public Layer[] layers = Array.Empty<Layer>();

        private const float W = 1980f, H = 1080f, Ppu = 100f;
        private const float Tau = 2f * Mathf.PI;
        private double _elapsed;

        private void OnEnable()
        {
            if (!targetCamera) targetCamera = Camera.main;
            _elapsed = 0;
            Sample(_elapsed);
        }

        private void LateUpdate()
        {
            _elapsed += (double)Time.unscaledDeltaTime * speed;
            Sample(_elapsed);
        }

        public void Sample(double seconds)
        {
            if (followCamera && targetCamera)
            {
                Camera cam = targetCamera;
                float depth = Mathf.Clamp(cameraDistance, cam.nearClipPlane + .01f, cam.farClipPlane - .01f);
                transform.SetPositionAndRotation(cam.transform.position + depth * cam.transform.forward,
                    cam.transform.rotation);
                float viewH = 2f * (cam.orthographic ? cam.orthographicSize :
                    depth * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad));
                float sy = viewH / H, sx = viewH * cam.aspect / W;
                transform.localScale = Vector3.one * (Ppu * (cover ? Mathf.Max(sx, sy) : Mathf.Min(sx, sy)));
            }
            foreach (Layer l in layers)
            {
                if (l == null || !l.target || l.frames == null || l.frames.Length == 0 || !l.frames[0]) continue;
                Rect r = l.frames[0].rect;
                float w = r.width, h = r.height;
                float x = l.topLeft.x, y = l.topLeft.y;
                float alpha = l.opacity;
                float t = l.cycleSeconds > 0 ? (float)((seconds / l.cycleSeconds) % 1.0) : 0f;
                float p = Mathf.Repeat(t + l.startPhase, 1f);
                float frameTime = p;

                switch (l.motion)
                {
                    case Motion.Drift:
                        x = Mathf.Round(Mathf.Repeat(t + (x + w) / (W + w), 1f) * (W + w)) - w;
                        break;
                    case Motion.Leaf:
                    case Motion.SmallLeaf:
                        x += Mathf.Round(550 * p + 76 * Mathf.Sin(Tau * 1.6f * p));
                        y += Mathf.Round(655 * p + 27 * Mathf.Sin(Tau * 3f * p));
                        alpha *= Mathf.SmoothStep(0f, 1f, p / .13f) * Mathf.SmoothStep(0f, 1f, (1f - p) / .21f);
                        frameTime = Mathf.Repeat(3f * p + l.startPhase, 1f);
                        break;
                    case Motion.Twinkle:
                        frameTime = p * l.cycleSeconds / .64f;
                        if (frameTime >= 1f) alpha = 0;
                        break;
                }
                int frame = Mathf.Clamp(Mathf.FloorToInt(frameTime * l.frames.Length), 0, l.frames.Length - 1);
                var sr = l.target;
                if (sr.sprite != l.frames[frame]) sr.sprite = l.frames[frame];
                Color color = new Color(1, 1, 1, alpha);
                if (sr.color != color) sr.color = color;
                Vector3 pos = new Vector3((x + w * .5f - W * .5f) / Ppu, (H * .5f - y - h * .5f) / Ppu, 0);
                if (sr.transform.localPosition != pos) sr.transform.localPosition = pos;
            }
        }
    }
}
