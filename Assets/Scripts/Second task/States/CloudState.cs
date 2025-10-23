public abstract class CloudState
{
    protected RainCloudController cloudController;

    public CloudState(RainCloudController controller)
    {
        cloudController = controller;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
