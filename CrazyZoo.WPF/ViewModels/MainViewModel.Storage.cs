using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using CrazyZoo.Core.Models;
using CrazyZoo.Core.Repositories;
using CrazyZoo.Core.Storage;

namespace CrazyZoo.WPF.ViewModels;

public partial class MainViewModel
{
    private readonly IWorldStorage _storage;

    private readonly Dictionary<string, IWorldStorage> _storages;

    private IWorldStorage GetStorage(string format)
    {
        return format switch
        {
            "JSON" => _storages["JsonWorldStorage"],
            "XML" => _storages["XmlWorldStorage"],

            "Database" => _storages.ContainsKey("EfWorldStorage")
                ? _storages["EfWorldStorage"]
                : _storages["DatabaseWorldStorage"],

            _ => _storage
        };
    }

    private WorldDto CreateWorldDto()
    {
		var world = new WorldDto
		{
			Animals = new List<AnimalDto>()
		};

		AddRepositoryToDto(world, _zooA, "Zoo A");
        AddRepositoryToDto(world, _zooB, "Zoo B");
        AddRepositoryToDto(world, _zooC, "Zoo C");

        return world;
    }

    private void AddRepositoryToDto(
        WorldDto world,
        Repository<Animal> repository,
        string group)
    {
        foreach (Animal animal in repository.GetAll())
        {
            world.Animals.Add(new AnimalDto
            {
                Id = animal.Id,
                Type = animal.GetType().Name,
                Name = animal.Name,
                Energy = animal.Energy,
                Happiness = animal.Happiness,
                Group = group
            });
        }
    }

    private Animal CreateAnimalFromDto(AnimalDto dto)
    {
        Animal animal = dto.Type switch
        {
            "Monkey" => new Monkey(dto.Name),
            "Penguin" => new Penguin(dto.Name),
            "Lion" => new Lion(dto.Name),
            "Parrot" => new Parrot(dto.Name),
            "Elephant" => new Elephant(dto.Name),
            "Giraffe" => new Giraffe(dto.Name),
            "Crocodile" => new Crocodile(dto.Name),
            "Kangaroo" => new Kangaroo(dto.Name),

            _ => throw new InvalidDataException(
                $"Unknown animal type: {dto.Type}")
        };

        animal.RestoreState(
            dto.Id,
            dto.Energy,
            dto.Happiness);

        return animal;
    }

    private void RestoreWorld(WorldDto world)
    {
        if (world.Animals == null)
            throw new InvalidDataException(
                "Animal data is missing.");

        var ids = new HashSet<Guid>();

        var restored =
            new List<(Animal Animal, string Group)>();

        // Validate everything before changing the current world.

        foreach (var dto in world.Animals)
        {
            if (dto == null)
                throw new InvalidDataException("Invalid animal.");

            if (!ids.Add(dto.Id))
                throw new InvalidDataException("Duplicate ID.");

            if (!RepositoryNames.Contains(dto.Group))
                throw new InvalidDataException("Invalid group.");

            Animal animal = CreateAnimalFromDto(dto);

            restored.Add((animal, dto.Group));
        }

        // Clear repositories only after successful validation.

        SelectedAnimal = null;

        _zooA.Clear();
        _zooB.Clear();
        _zooC.Clear();

        _monkeys.Clear();
        _penguins.Clear();
        _lions.Clear();
        _parrots.Clear();
        _elephants.Clear();
        _giraffes.Clear();
        _crocodiles.Clear();
        _kangaroos.Clear();

        foreach (var item in restored)
        {
            switch (item.Group)
            {
                case "Zoo A":
                    _zooA.AddRestored(item.Animal);
                    break;

                case "Zoo B":
                    _zooB.AddRestored(item.Animal);
                    break;

                case "Zoo C":
                    _zooC.AddRestored(item.Animal);
                    break;
            }

            AddRestoredToTypeRepository(item.Animal);
        }

        LoadSelectedRepository();

        AddLog("World restored successfully.");
    }

    private void AddRestoredToTypeRepository(Animal animal)
    {
        switch (animal)
        {
            case Monkey a:
                _monkeys.AddRestored(a);
                break;

            case Penguin a:
                _penguins.AddRestored(a);
                break;

            case Lion a:
                _lions.AddRestored(a);
                break;

            case Parrot a:
                _parrots.AddRestored(a);
                break;

            case Elephant a:
                _elephants.AddRestored(a);
                break;

            case Giraffe a:
                _giraffes.AddRestored(a);
                break;

            case Crocodile a:
                _crocodiles.AddRestored(a);
                break;

            case Kangaroo a:
                _kangaroos.AddRestored(a);
                break;
        }
    }

    public async Task SaveWorldAsync(string format, string path)
    {
        var world = CreateWorldDto();

        await GetStorage(format).SaveAsync(world, path);

        AddLog($"World saved: {format}");
    }

    public async Task LoadWorldAsync(string format, string path)
    {
        var world = await GetStorage(format).LoadAsync(path);

        RestoreWorld(world);

        AddLog($"World loaded: {format}");
    }

    public void MoveSelectedAnimal(string target)
    {
        if (SelectedAnimal == null)
            return;

        if (target == SelectedRepositoryName)
            return;

        if (!RepositoryNames.Contains(target))
            return;

        Animal animal = SelectedAnimal;

        Repository<Animal> destination = target switch
        {
            "Zoo A" => _zooA,
            "Zoo B" => _zooB,
            "Zoo C" => _zooC,
            _ => throw new ArgumentException("Invalid group.")
        };

        CurrentRepository.Remove(animal);
        destination.Add(animal);

        SelectedRepositoryName = target;
        SelectedAnimal = animal;

        AddLog($"{animal.Name} moved to {target}");
    }
}
