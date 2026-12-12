public interface ISlimeState : IBinarySerializable
{
    ISlimeState GetNextState(Slime slime, World world);
}
