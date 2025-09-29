using System.Collections.Generic;
using UnityEngine;

namespace Ritualfall
{
public class AltarView : MonoBehaviour
{
    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    [SerializeField]
    private Light _light;

    [SerializeField]
    private Vector2 _lightIntensityMinMax;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private List<ParticleSystem> _particleSystems;

    private Color _defaultEmissionColor;

    private void Start()
    {
        _meshRenderer.material.GetColor(Emission);
        _meshRenderer.material.SetColor(Emission, Color.black);

        BlendState(0f);
        ToggleParticles(false);
    }

    public void BlendState(float value)
    {
        _light.intensity = Mathf.Lerp(_lightIntensityMinMax.x, _lightIntensityMinMax.y, value);
        _meshRenderer.material.SetColor(Emission, Color.Lerp(Color.black, _defaultEmissionColor, value));
    }

    public void ToggleParticles(bool value)
    {
        foreach (var ps in _particleSystems)
        {
            if (value)
                ps.Play();
            else
                ps.Stop();
        }
    }
}
}