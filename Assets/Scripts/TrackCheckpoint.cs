using UnityEngine;

/// <summary>
/// Контрольная точка круговой трассы. Индекс задаёт обязательный порядок
/// прохождения: круг засчитывается только после всех точек по порядку.
/// </summary>
public sealed class TrackCheckpoint : MonoBehaviour
{
    [SerializeField] private int _index;

    public int Index => _index;

    /// <summary>Назначение индекса сборщиком сцены.</summary>
    public void SetIndex(int index)
    {
        _index = index;
    }
}
