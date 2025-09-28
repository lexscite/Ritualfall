using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ritualfall
{
[Serializable]
public class SessionConfig
{
    [SerializeField]
    private int _gridSize;

    [SerializeField]
    private Vector2 _lengthMinMax;

    [SerializeField]
    private Vector2 _gravityMinMax;

    [SerializeField]
    private Vector2 _amplitudeMinMax;

    [SerializeField]
    private float _maxSwingWidth;

    [SerializeField]
    private List<Color> _colors;

    public int GridSize => _gridSize;

    public Vector3 LengthMinMax => _lengthMinMax;

    public Vector2 GravityMinMax => _gravityMinMax;

    public Vector2 AmplitudeMinMax => _amplitudeMinMax;

    public float MaxSwingWidth => _maxSwingWidth;

    public IReadOnlyList<Color> Colors => _colors;
}
}