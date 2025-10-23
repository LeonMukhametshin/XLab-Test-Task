using UnityEngine;

public class RainingState : CloudState
{
    public RainingState(RainCloudController controller, Transform target) : base(controller)
    {
        controller.transform.position = controller.GetTargetPosition(target);
    }

    public override void Enter()
    {
        cloudController.StartRain();
    }

    public override void Update() { }

    public override void Exit()
    {
        cloudController.StopRain();
    }
}