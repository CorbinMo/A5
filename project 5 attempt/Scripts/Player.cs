using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 220f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 v = Vector2.Zero;
        v.X = Input.GetActionStrength("ui_right") - Input.GetActionStrength("ui_left");
        v.Y = Input.GetActionStrength("ui_down") - Input.GetActionStrength("ui_up");

        if (v.Length() > 0)
            Velocity = v.Normalized() * Speed;
        else
            Velocity = Vector2.Zero;

        MoveAndSlide();
    }
}