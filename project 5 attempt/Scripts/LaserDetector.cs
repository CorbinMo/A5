using Godot;

public partial class LaserDetector : Node2D
{
    [Export] public float LaserLength = 500f;
    [Export] public Color LaserColorNormal = new Color(0,1,0);
    [Export] public Color LaserColorAlert = new Color(1,0,0);
    [Export] public NodePath PlayerPath;

    private RayCast2D _ray;
    private Line2D _line;
    private Node2D _player;
    private bool _alarm = false;

    public override void _Ready()
    {
        _ray = new RayCast2D();
        _ray.TargetPosition = new Vector2(LaserLength, 0);
        _ray.Enabled = true;
        AddChild(_ray);

        _line = new Line2D();
        _line.Width = 4;
        _line.DefaultColor = LaserColorNormal;
        _line.AddPoint(new Vector2(0,0));
        _line.AddPoint(new Vector2(LaserLength,0));
        AddChild(_line);

        if (PlayerPath != null)
        {
            _player = GetNode<Node2D>(PlayerPath);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _ray.ForceRaycastUpdate();
        if (_ray.IsColliding())
        {
            var p = _ray.GetCollisionPoint();
            _line.SetPointPosition(1, ToLocal(p));
            var collider = _ray.GetCollider();
            if (!_alarm && collider == _player)
            {
                TriggerAlarm();
            }
        }
        else
        {
            _line.SetPointPosition(1, new Vector2(LaserLength,0));
            if (_alarm)
            {
                ResetAlarm();
            }
        }
    }

    private void TriggerAlarm()
    {
        _alarm = true;
        _line.DefaultColor = LaserColorAlert;
        GD.Print("ALARM! Player detected!");
    }

    private void ResetAlarm()
    {
        _alarm = false;
        _line.DefaultColor = LaserColorNormal;
    }
}