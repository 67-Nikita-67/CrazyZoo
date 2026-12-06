using System;

namespace CrazyZoo.Core.Storage;

public abstract class AnimalEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Energy { get; set; }
    public int Happiness { get; set; }
    public string Group { get; set; } = "";
}

public class MonkeyEntity : AnimalEntity
{
}
public class PenguinEntity : AnimalEntity
{
}

public class LionEntity : AnimalEntity
{
}

public class ParrotEntity : AnimalEntity
{
}
public class ElephantEntity : AnimalEntity
{
}
public class GiraffeEntity : AnimalEntity
{
}

public class CrocodileEntity : AnimalEntity
{
}

public class KangarooEntity : AnimalEntity
{
}