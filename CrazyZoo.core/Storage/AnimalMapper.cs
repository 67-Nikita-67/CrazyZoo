using System;
namespace CrazyZoo.Core.Storage;

public static class AnimalMapper
{
    public static AnimalEntity ToEntity(AnimalDto animal)
    {
        AnimalEntity entity = animal.Type switch
        {
            "Monkey" => new MonkeyEntity(),
            "Penguin" => new PenguinEntity(),
            "Lion" => new LionEntity(),
            "Parrot" => new ParrotEntity(),
            "Elephant" => new ElephantEntity(),
            "Giraffe" => new GiraffeEntity(),
            "Crocodile" => new CrocodileEntity(),
            "Kangaroo" => new KangarooEntity(),

            _ => throw new InvalidOperationException(
                $"Unknown animal type: {animal.Type}")
        };

        entity.Id = animal.Id;
        entity.Name = animal.Name;
        entity.Energy = animal.Energy;
        entity.Happiness = animal.Happiness;
        entity.Group = animal.Group;

        return entity;
    }
    public static AnimalDto ToDto(AnimalEntity animal)
    {
        return new AnimalDto
        {
            Id = animal.Id,

            Type = animal switch
            {
                MonkeyEntity => "Monkey",
                PenguinEntity => "Penguin",
                LionEntity => "Lion",
                ParrotEntity => "Parrot",
                ElephantEntity => "Elephant",
                GiraffeEntity => "Giraffe",
                CrocodileEntity => "Crocodile",
                KangarooEntity => "Kangaroo",

                _ => throw new InvalidOperationException(
                    "Unknown animal type")
            },

            Name = animal.Name,
            Energy = animal.Energy,
            Happiness = animal.Happiness,
            Group = animal.Group
        };
    }
}