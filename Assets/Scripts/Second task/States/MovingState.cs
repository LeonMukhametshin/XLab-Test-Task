using UnityEngine;

public class MovingState : CloudState
{
    public MovingState(RainCloudController controller, Transform target) : base(controller) { }

    public override void Enter()
    {
        cloudController.StopRain();
    }

    public override void Update() { }

    public override void Exit() { }
}