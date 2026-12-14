using UnityEngine;

/// <summary>
/// Учёт кругов по контрольным точкам: принимает только строго следующую
/// точку последовательности, пересечение точки 0 после полного круга
/// засчитывает круг и запускает таймер заново.
/// </summary>
public sealed class LapTracker : MonoBehaviour
{
    [SerializeField] private TrackCheckpoint[] _checkpoints;
    [SerializeField] private bool _showHud = true;

    private int _expected;          // индекс следующей обязательной точки
    private bool _started;          // стартовый отрезок пройден
    private float _lapStartTime;
    private int _lapsCompleted;

    public int LapsCompleted => _lapsCompleted;
    public int NextCheckpoint => _expected;
    public bool Started => _started;
    public float LastLapTime { get; private set; }
    public float CurrentLapTime => _started ? Time.time - _lapStartTime : 0f;
    public TrackCheckpoint[] Checkpoints => _checkpoints;

    /// <summary>Назначение массива точек сборщиком сцены.</summary>
    public void SetCheckpoints(TrackCheckpoint[] checkpoints)
    {
        _checkpoints = checkpoints;
        _expected = 0;
        _started = false;
        _lapsCompleted = 0;
        LastLapTime = 0f;
        _lapStartTime = Time.time;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_checkpoints == null || _checkpoints.Length == 0) return;

        var cp = other.GetComponentInParent<TrackCheckpoint>();
        if (cp == null) return;
        if (cp.Index != _expected) return;   // мимо очереди — игнорируем

        if (cp.Index == 0)
        {
            if (_started)
            {
                _lapsCompleted++;
                LastLapTime = Time.time - _lapStartTime;
                Debug.Log("[Course] Круг " + _lapsCompleted + " пройден за " + LastLapTime.ToString("F2") + " с");
            }
            _started = true;
            _lapStartTime = Time.time;
            _expected = 1 % _checkpoints.Length;
        }
        else
        {
            _expected = (cp.Index + 1) % _checkpoints.Length;
        }
    }

    private void OnGUI()
    {
        if (!_showHud) return;

        const float w = 300f;
        const float h = 62f;
        var rect = new Rect(10f, Screen.height - h - 10f, w, h);
        GUI.Box(rect, "");
        GUI.Label(new Rect(rect.x + 8f, rect.y + 6f, w - 16f, h - 12f),
            "Круг: " + _lapsCompleted + "   Время: " + CurrentLapTime.ToString("F1") + " с\n" +
            "Последний круг: " + (LastLapTime > 0f ? LastLapTime.ToString("F2") + " с" : "—") + "\n" +
            "Следующая точка: " + (_started || _expected > 0 ? (_expected + 1).ToString() : "1"));
    }
}
