public class SlimeNormalJumpState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        return new SlimeIdleState();
    }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeNormalJumpState();
    }
}
