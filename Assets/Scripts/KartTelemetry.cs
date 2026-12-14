using UnityEngine;

/// <summary>
/// Телеметрия картинга (OnGUI): скорость м/с и км/ч, rpm, момент двигателя,
/// Fx задней оси, Fy передней оси, v_lat каждого колеса + состояние ручника и газа.
/// </summary>
public sealed class KartTelemetry : MonoBehaviour
{
    [SerializeField] private KartController _kart;

    private GUIStyle _boxStyle;
    private GUIStyle _labelStyle;

    public void SetKart(KartController kart) => _kart = kart;

    private void OnGUI()
    {
        if (_kart == null) return;

        if (_boxStyle == null)
        {
            _boxStyle = new GUIStyle(GUI.skin.box);
            _boxStyle.alignment = TextAnchor.UpperLeft;
            _boxStyle.fontSize = 13;
            _boxStyle.normal.textColor = Color.white;
            _boxStyle.padding = new RectOffset(10, 10, 8, 8);

            _labelStyle = new GUIStyle();
            _labelStyle.fontSize = 13;
            _labelStyle.normal.textColor = Color.white;
        }

        WheelState[] w = _kart.Wheels;
        float rearFx = w[KartController.RearLeft].Fx + w[KartController.RearRight].Fx;
        float frontFy = w[KartController.FrontLeft].Fy + w[KartController.FrontRight].Fy;
        float speed = _kart.ForwardSpeed;
        KartEngine engine = _kart.Engine;

        string text =
            $"Скорость: {speed:0.0} м/с ({speed * 3.6f:0} км/ч)\n" +
            $"RPM: {(engine != null ? engine.CurrentRpm : 0f):0} / {(engine != null ? engine.MaxRpm : 0f):0}   Момент: {_kart.EngineTorque:0} Н·м\n" +
            $"Fx задней оси: {rearFx:0} Н   Fy передней оси: {frontFy:0} Н\n" +
            $"v_lat колёс (FL FR RL RR): {w[0].VLat:0.0}  {w[1].VLat:0.0}  {w[2].VLat:0.0}  {w[3].VLat:0.0} м/с\n" +
            $"Газ: {_kart.ThrottleInput * 100f:0}%   Руль: {_kart.SteerInput * _kart.MaxSteerAngle:0}°   " +
            $"Ручник: {(_kart.HandbrakeActive ? "ВКЛ" : "выкл")}";

        GUI.Box(new Rect(10, 10, 430, 110), text, _boxStyle);
    }
}
