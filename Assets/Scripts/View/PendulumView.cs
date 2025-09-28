using UnityEngine;

namespace Ritualfall
{
public class PendulumView : MonoBehaviour
{
    [SerializeField]
    private Transform _axle;

    [SerializeField]
    public Transform _tokenContainer;

    private float _time;
    private float _length;
    private float _gravity;
    private float _amplitude;

    public Vector3 Velocity { get; private set; }
    public Vector3 AngularVelocity { get; private set; }

    public void AddTime(float t)
    {
        _time += t;

        var omega = Mathf.Sqrt(_gravity / _length);
        var angleRad = _amplitude * Mathf.Cos(omega * _time);
        var angleDeg = angleRad * Mathf.Rad2Deg;
        var thetaDot = -_amplitude * omega * Mathf.Sin(omega * _time);

        _axle.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
        _tokenContainer.localPosition = new Vector3(0f, -_length, 0f);

        var tangentLocal = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f);
        var worldTangent = _axle.TransformDirection(tangentLocal);

        Velocity = worldTangent * (thetaDot * _length);
        AngularVelocity = _axle.TransformDirection(new Vector3(0f, 0f, thetaDot));
    }

    public void Restart(float length, float gravity, float amplitude, float maxSwingWidth)
    {
        _time = Random.Range(0f, 10f);
        _length = length;
        _gravity = gravity;
        _amplitude = amplitude;
        var maxAmplitude = Mathf.Asin(Mathf.Min(1f, maxSwingWidth * 0.5f / _length));
        _amplitude = Mathf.Min(amplitude, maxAmplitude);
    }

    public Transform GetTokenContainer() { return _tokenContainer; }
}
}