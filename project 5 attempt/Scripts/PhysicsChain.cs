using Godot;
using System.Collections.Generic;

public partial class PhysicsChain : Node2D
{
    [Export] public int ChainSegments = 6;
    [Export] public float SegmentDistance = 28f;
    [Export] public PackedScene SegmentScene;
    private List<RigidBody2D> _segments = new List<RigidBody2D>();

    public override void _Ready()
    {
        if (SegmentScene == null)
        {
            GD.Print("Assign SegmentScene in the inspector to Scenes/ChainSegment/ChainSegment.tscn");
            return;
        }
        CreateChain();
    }

    private void CreateChain()
    {
        RigidBody2D previous = null;
        for (int i = 0; i < ChainSegments; i++)
        {
            var seg = SegmentScene.Instantiate<RigidBody2D>();
            AddChild(seg);
            seg.Position = new Vector2(0, i * SegmentDistance);
            _segments.Add(seg);

            if (i == 0)
            {
                // anchor first segment by making it a static body substitute
                seg.Mode = RigidBody2D.ModeEnum.Static;
            }
            else
            {
                var joint = new PinJoint2D();
                AddChild(joint);
                joint.NodeA = seg.GetPath();
                joint.NodeB = previous.GetPath();
                joint.Position = seg.Position - new Vector2(0, SegmentDistance * 0.5f);
            }

            previous = seg;
        }
    }

    public void ApplyForceToSegment(int segmentIndex, Vector2 force)
    {
        if (segmentIndex < 0 || segmentIndex >= _segments.Count) return;
        _segments[segmentIndex].ApplyImpulse(Vector2.Zero, force);
    }
}