using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace CrazyZoo.Core.Storage;

public class DatabaseWorldStorage : IWorldStorage
{
    private const string MasterConnection =
        @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";

    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=CrazyZooDB;Integrated Security=True;TrustServerCertificate=True;";

    private async Task InitializeAsync(CancellationToken token)
    {
        using (var connection = new SqlConnection(MasterConnection))
        {
            await connection.OpenAsync(token);

            using var command = connection.CreateCommand();

            command.CommandText = """
                IF DB_ID('CrazyZooDB') IS NULL
                    CREATE DATABASE CrazyZooDB;
                """;

            await command.ExecuteNonQueryAsync(token);
        }

        using var db = new SqlConnection(ConnectionString);

        await db.OpenAsync(token);

        using var create = db.CreateCommand();

        create.CommandText = """
            IF OBJECT_ID('dbo.ZooGroups', 'U') IS NULL
            BEGIN
                CREATE TABLE ZooGroups
                (
                    Name NVARCHAR(50) PRIMARY KEY
                );

                INSERT INTO ZooGroups VALUES
                    ('Zoo A'), ('Zoo B'), ('Zoo C');
            END;

            IF OBJECT_ID('dbo.Animals', 'U') IS NULL
            BEGIN
                CREATE TABLE Animals
                (
                    Id UNIQUEIDENTIFIER PRIMARY KEY,
                    Type NVARCHAR(50) NOT NULL,
                    Name NVARCHAR(20) NOT NULL,
                    Energy INT NOT NULL
                        CHECK (Energy BETWEEN 0 AND 100),
                    Happiness INT NOT NULL
                        CHECK (Happiness BETWEEN 0 AND 100),
                    GroupName NVARCHAR(50) NOT NULL,
                    FOREIGN KEY (GroupName)
                        REFERENCES ZooGroups(Name)
                );
            END;

            IF OBJECT_ID('dbo.WorldState', 'U') IS NULL
            BEGIN
                CREATE TABLE WorldState
                (
                    Id INT PRIMARY KEY
                );
            END;
            """;

        await create.ExecuteNonQueryAsync(token);
    }

    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        await InitializeAsync(token);

        using var connection =
            new SqlConnection(ConnectionString);

        await connection.OpenAsync(token);

        using var transaction = connection.BeginTransaction();

        try
        {
            using var delete = connection.CreateCommand();

            delete.Transaction = transaction;
            delete.CommandText = "DELETE FROM Animals";

            await delete.ExecuteNonQueryAsync(token);

            foreach (var animal in world.Animals)
            {
                using var command = connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = """
                    INSERT INTO Animals
                    (Id, Type, Name, Energy, Happiness, GroupName)
                    VALUES
                    (@Id, @Type, @Name, @Energy,
                     @Happiness, @GroupName)
                    """;

                command.Parameters.AddWithValue("@Id", animal.Id);
                command.Parameters.AddWithValue("@Type", animal.Type);
                command.Parameters.AddWithValue("@Name", animal.Name);
                command.Parameters.AddWithValue("@Energy", animal.Energy);
                command.Parameters.AddWithValue("@Happiness", animal.Happiness);
                command.Parameters.AddWithValue("@GroupName", animal.Group);

                await command.ExecuteNonQueryAsync(token);
            }

            using var mark = connection.CreateCommand();
            mark.Transaction = transaction;
            mark.CommandText = """
                IF NOT EXISTS (SELECT 1 FROM WorldState WHERE Id = 1)
                    INSERT INTO WorldState VALUES (1);
                """;

            await mark.ExecuteNonQueryAsync(token);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        await InitializeAsync(token);

        var world = new WorldDto
        {
            Animals = new List<AnimalDto>()
        };

        using var connection =
            new SqlConnection(ConnectionString);

        await connection.OpenAsync(token);

        using var check = connection.CreateCommand();
        check.CommandText =
            "SELECT COUNT(*) FROM WorldState WHERE Id = 1";

        if ((int)(await check.ExecuteScalarAsync(token))! == 0)
            throw new InvalidDataException("No saved world in database.");

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Type, Name, Energy, Happiness, GroupName
            FROM Animals
            """;

        using var reader =
            await command.ExecuteReaderAsync(token);

        while (await reader.ReadAsync(token))
        {
            world.Animals.Add(new AnimalDto
            {
                Id = reader.GetGuid(0),
                Type = reader.GetString(1),
                Name = reader.GetString(2),
                Energy = reader.GetInt32(3),
                Happiness = reader.GetInt32(4),
                Group = reader.GetString(5)
            });
        }

        return world;
    }
}
