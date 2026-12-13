public class SlimeWaitingState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer <= 0)
            return new SlimeIdleState();

        return this;
    }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeWaitingState();
    }
}
