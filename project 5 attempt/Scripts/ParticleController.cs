using Godot;
using System;

public partial class ParticleController : GpuParticles2D
{
    private ShaderMaterial _shaderMaterial;
    private float _time = 0f;

    public override void _Ready()
    {
        var shader = GD.Load<Shader>("res://Shaders/custom_particle.gdshader");
        _shaderMaterial = new ShaderMaterial();
        _shaderMaterial.Shader = shader;
        ProcessMaterial = _shaderMaterial;

        Amount = 250;
        Lifetime = 3f;
        SpeedScale = 1.0f;
        Emitting = true;
    }

    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (_shaderMaterial != null)
            _shaderMaterial.SetShaderParameter("TIME", _time);
    }
}