public interface ISlimeState : IBinarySerializable
{
    ISlimeState GetNextState(Slime slime, World world);
    void OnEnter(Slime slime, Player? target);
    void Update(Slime slime, World world, Player? target);
}
