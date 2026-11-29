using System;

namespace CrazyZoo.Core.Storage;

public class AnimalDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public int Energy { get; set; }
    public int Happiness { get; set; }
    public string Group { get; set; } = "";
}