public class SlimeWaitingState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer <= 0)
            return new SlimeIdleState();

        return this;
    }

    public void OnEnter(Slime slime, Player? target) { }

    public void Update(Slime slime, World world, Player? target)
    {
        if (slime.JumpTimer > 0)
            slime.JumpTimer--;
    }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeWaitingState();
    }
}
