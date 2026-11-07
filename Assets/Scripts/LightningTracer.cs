using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LightningTracer : ShotTracer
{
    [SerializeField] private float lifetime = 0.25f;
    [SerializeField] private float segmentLength = 0.6f;      // distance between points
    [SerializeField] private float jitter = 0.3f;             // how far points stray from the line
    [SerializeField] private float flickerInterval = 0.03f;   // seconds between re-rolls
    [SerializeField] private float startWidth = 0.12f;
    [SerializeField] private Color color = new Color(0.6f, 0.8f, 1f, 1f);
    [SerializeField] private int maxPoints = 80;

    private LineRenderer _line;
    private Vector3 _from, _to;
    private float _age, _nextFlicker;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
    }

    public override void Init(Vector3 from, Vector3 to)
    {
        _from = from;
        _to = to;
        Rebuild();
    }

    private void Update()
    {
        _age += Time.deltaTime;
        float t = _age / lifetime;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        if (_age >= _nextFlicker)
        {
            _nextFlicker = _age + flickerInterval;
            Rebuild();
        }

        // Fade the alpha and thin the bolt out as it ages
        var c = color;
        c.a = 1f - t;
        _line.startColor = c;
        _line.endColor = c;
        _line.widthMultiplier = startWidth * (1f - t);
    }

    private void Rebuild()
    {
        Vector3 delta = _to - _from;
        float dist = delta.magnitude;
        if (dist < 0.01f) return;

        Vector3 dir = delta / dist;

        // Two directions perpendicular to the shot, to offset points in
        Vector3 side = Vector3.Cross(dir, Vector3.up);
        if (side.sqrMagnitude < 0.001f) side = Vector3.Cross(dir, Vector3.right);
        side.Normalize();
        Vector3 up = Vector3.Cross(dir, side);

        int count = Mathf.Clamp(Mathf.CeilToInt(dist / segmentLength) + 1, 2, maxPoints);
        _line.positionCount = count;

        _line.SetPosition(0, _from);
        _line.SetPosition(count - 1, _to);

        for (int i = 1; i < count - 1; i++)
        {
            float f = i / (float)(count - 1);
            Vector3 p = _from + dir * (dist * f);

            // Less jitter near the ends so the bolt stays anchored at both points
            float taper = Mathf.Sin(f * Mathf.PI);
            Vector2 r = Random.insideUnitCircle * (jitter * taper);

            _line.SetPosition(i, p + side * r.x + up * r.y);
        }
    }
}