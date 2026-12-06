using System;

namespace CrazyZoo.Core.Models;

public sealed record AnimalName
{
    public string Value { get; }

    public AnimalName(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            value.Trim().Length > 20)
        {
            throw new ArgumentException(
                "Name must contain 1-20 characters.");
        }

        Value = value.Trim();
    }

    public override string ToString()
    {
        return Value;
    }
}