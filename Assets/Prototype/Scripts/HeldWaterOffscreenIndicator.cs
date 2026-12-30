using UnityEngine;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(490)]
    [RequireComponent(typeof(WaterStream))]
    public sealed class HeldWaterOffscreenIndicator : MonoBehaviour
    {
        [SerializeField] Camera view;
        [SerializeField] Color color = new Color(.53f, .86f, 1f, .8f);
        [SerializeField, Min(8f)] float size = 22f;
        [SerializeField, Min(0f)] float edgePadding = 24f;
        [SerializeField, Range(0f, .1f)] float reentryMargin = .025f;

        WaterStream water;
        Texture2D arrow;
        bool visible;
        Vector2 position;
        Vector2 screenDirection = Vector2.down;

        void Awake()
        {
            water = GetComponent<WaterStream>();
            arrow = BuildArrow();
        }

        void LateUpdate()
        {
            if (view == null || !view.isActiveAndEnabled || !HeldWaterGroundRing.TryGetHead(water, out var head))
            {
                visible = false;
                screenDirection = Vector2.down;
                return;
            }

            var viewport = view.WorldToViewportPoint(head);
            float margin = visible ? reentryMargin : 0f;
            bool inside = viewport.z > 0f
                && viewport.x >= margin && viewport.x <= 1f - margin
                && viewport.y >= margin && viewport.y <= 1f - margin;
            visible = !inside;
            if (!visible) return;

            // Camera-space lateral components retain their sign behind the camera.
            // Close to directly behind, retain the previous edge rather than flip on tiny movements.
            var local = view.transform.InverseTransformPoint(head).normalized;
            var rect = view.pixelRect;
            var direction = new Vector2(local.x * view.projectionMatrix.m00 * rect.width,
                                        -local.y * view.projectionMatrix.m11 * rect.height);
            float deadZone = viewport.z <= 0f ? Mathf.Min(rect.width, rect.height) * .035f : .001f;
            if (direction.sqrMagnitude > deadZone * deadZone) screenDirection = direction.normalized;

            float inset = edgePadding + size * .5f;
            var half = new Vector2(Mathf.Max(1f, rect.width * .5f - inset),
                                   Mathf.Max(1f, rect.height * .5f - inset));
            float distance = 1f / Mathf.Max(Mathf.Abs(screenDirection.x) / half.x,
                                            Mathf.Abs(screenDirection.y) / half.y);
            position = new Vector2(rect.center.x, Screen.height - rect.center.y) + screenDirection * distance;
        }

        void OnGUI()
        {
            if (!visible || arrow == null || Event.current.type != EventType.Repaint) return;
            var previousMatrix = GUI.matrix;
            var previousColor = GUI.color;
            float rotation = Mathf.Atan2(screenDirection.y, screenDirection.x) * Mathf.Rad2Deg + 90f;
            GUIUtility.RotateAroundPivot(rotation, position);
            GUI.color = color;
            GUI.DrawTexture(new Rect(position.x - size * .5f, position.y - size * .5f, size, size), arrow);
            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }

        static Texture2D BuildArrow()
        {
            const int resolution = 32;
            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                name = "Water direction chevron",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[resolution * resolution];
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float horizontal = Mathf.Abs(x + .5f - resolution * .5f);
                float fromTip = resolution - y - .5f;
                float distance = Mathf.Abs(fromTip - (6f + horizontal * 1.25f));
                float alpha = Mathf.Clamp01(2.8f - distance) * Mathf.Clamp01(13f - horizontal);
                pixels[y * resolution + x] = new Color32(255, 255, 255, (byte)(255f * alpha));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        void OnDisable()
        {
            visible = false;
            screenDirection = Vector2.down;
        }

        void OnDestroy()
        {
            if (arrow != null) Destroy(arrow);
        }
    }
}
