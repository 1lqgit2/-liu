using UnityEngine;
using RootMotion.Dynamics;
using _Content.InGame.Characters;

namespace Shihua
{
    // 古风立绘跟随脚本：
    // 1) 跟随角色骨盆位移，始终正面朝相机（不随布娃娃翻转）；
    // 2) 加入程序化动态：待机呼吸摆动、攀爬时上下节奏、腾空时按速度倾斜拉伸，
    //    让静态立绘看起来"有动作"，而不是钉在原地。
    public class HeroPortraitBillboard : MonoBehaviour
    {
        [Header("跟随")]
        [Tooltip("竖直方向偏移，让立绘中心对齐角色身体")]
        public float yOffset = 0.02f;
        [Tooltip("朝相机方向的深度偏移，避免被场景遮挡")]
        public float zOffset = -0.05f;

        [Header("程序化动态")]
        [Tooltip("是否启用呼吸/摆动等动态")]
        public bool useMotion = true;
        [Tooltip("待机呼吸幅度(单位)")]
        public float idleBob = 0.015f;
        [Tooltip("攀爬节奏幅度(单位)")]
        public float climbBob = 0.028f;
        [Tooltip("最大倾斜角度")]
        public float maxTilt = 5f;
        [Tooltip("速度超过该值视为腾空")]
        public float flySpeedThreshold = 1.2f;

        private PuppetMaster _puppet;
        private PuppetController _controller;
        private Rigidbody _body;
        private Camera _cam;
        private Vector3 _baseScale;
        private float _t;

        private void Start()
        {
            _baseScale = transform.localScale;
            ResolveBody();
        }

        private void ResolveBody()
        {
            if (_puppet == null)
            {
                _puppet = GetComponentInParent<PuppetMaster>();
                if (_puppet == null)
                {
                    Transform scope = transform.parent != null ? transform.parent : transform.root;
                    if (scope != null)
                        _puppet = scope.GetComponentInChildren<PuppetMaster>(true);
                }
            }

            if (_controller == null)
            {
                _controller = GetComponentInParent<PuppetController>();
                if (_controller == null)
                {
                    Transform scope = transform.parent != null ? transform.parent : transform.root;
                    if (scope != null)
                        _controller = scope.GetComponentInChildren<PuppetController>(true);
                }
            }

            if (_puppet != null && _puppet.muscles != null && _puppet.muscles.Length > 0)
            {
                var muscle = _puppet.muscles[0];
                if (muscle != null)
                    _body = muscle.rigidbody;
            }
        }

        private void LateUpdate()
        {
            if (_body == null)
            {
                ResolveBody();
                if (_body == null) return;
            }

            _t += Time.deltaTime;

            Vector3 vel = _body.velocity;
            float speed = new Vector2(vel.x, vel.y).magnitude;
            bool grabbing = _controller != null && _controller.IsGrabbing();
            bool flying = !grabbing && speed > flySpeedThreshold;

            // ---- 位置跟随骨盆 ----
            Vector3 p = _body.position;
            p.z += zOffset;

            float bob = 0f;
            if (useMotion)
            {
                if (flying)
                    bob = Mathf.Sin(_t * 9f) * 0.006f;
                else if (grabbing)
                    bob = Mathf.Sin(_t * 6f) * climbBob;
                else
                    bob = Mathf.Sin(_t * 2.1f) * idleBob;
            }
            p.y += yOffset + bob;
            transform.position = p;

            // ---- 朝向相机 + 动态倾斜 ----
            if (_cam == null || !_cam.enabled)
                _cam = Camera.main;
            Quaternion face = _cam != null ? _cam.transform.rotation : Quaternion.identity;

            float tilt = 0f;
            if (useMotion)
            {
                if (flying)
                    tilt = Mathf.Clamp(-vel.x * 4f, -maxTilt * 1.6f, maxTilt * 1.6f);
                else if (grabbing)
                    tilt = Mathf.Sin(_t * 3.2f) * (maxTilt * 0.5f);
                else
                    tilt = Mathf.Sin(_t * 1.3f) * 1.2f;
            }
            transform.rotation = face * Quaternion.Euler(0f, 0f, tilt);

            // ---- 腾空轻微拉伸 ----
            if (useMotion)
            {
                float stretch = 1f;
                if (flying)
                    stretch = 1f + Mathf.Clamp(speed * 0.012f, 0f, 0.08f);
                transform.localScale = new Vector3(_baseScale.x / Mathf.Sqrt(stretch), _baseScale.y * stretch, _baseScale.z);
            }
        }
    }
}
