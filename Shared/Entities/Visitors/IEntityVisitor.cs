public interface IEntityVisitor
{
    void Visit(Player player);

    void Visit(HeavyBullet bullet);
    void Visit(PiercingBullet bullet);
    void Visit(SimpleBullet bullet);

    void Visit(Bat bat);
    void Visit(Cow cow);
    void Visit(Eagle eagle);
    void Visit(Harpy harpy);
    void Visit(Slime slime);
    void Visit(Spider spider);

    string GetResult();
}
