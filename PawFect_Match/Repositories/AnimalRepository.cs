
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AnimalRepository
    {
        // Retrieve all available animals.
        public List<Animal> GetAllAnimals()
        {
            List<Animal> animals = new List<Animal>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT a.AnimalID, a.Name, a.Species, a.Breed,
                   a.Age, a.Gender, a.Size, a.ActivityLevel,
                   a.Description, a.PhotoPath, a.Status,
                   a.CreatedAt, a.IsArchived,
                   d.TrainingStatus,
                   c.Temperament, c.IndoorPreference
            FROM tbl_Animals a
            LEFT JOIN tbl_Dogs d ON a.AnimalID = d.AnimalID
            LEFT JOIN tbl_Cats c ON a.AnimalID = c.AnimalID
            ORDER BY a.CreatedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Animal animal = CreateAnimalFromReader(reader);

                            if (animal != null)
                                animals.Add(animal);
                        }
                    }
                }
            }

            return animals;
        }

        public Animal GetAnimalByIDForManagement(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT a.AnimalID, a.Name, a.Species, a.Breed,
                   a.Age, a.Gender, a.Size, a.ActivityLevel,
                   a.Description, a.PhotoPath, a.Status,
                   a.CreatedAt, a.IsArchived,
                   d.TrainingStatus,
                   c.Temperament, c.IndoorPreference
            FROM tbl_Animals a
            LEFT JOIN tbl_Dogs d ON a.AnimalID = d.AnimalID
            LEFT JOIN tbl_Cats c ON a.AnimalID = c.AnimalID
            WHERE a.AnimalID = @AnimalID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return CreateAnimalFromReader(reader);
                    }
                }
            }

            return null;
        }

        public List<Animal> GetAvailableAnimals()
        {
            List<Animal> animals = new List<Animal>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT a.AnimalID, a.Name, a.Species, a.Breed,
                   a.Age, a.Gender, a.Size, a.ActivityLevel,
                   a.Description, a.PhotoPath, a.Status,
                   a.CreatedAt, a.IsArchived,
                   d.TrainingStatus,
                   c.Temperament, c.IndoorPreference
            FROM tbl_Animals a
            LEFT JOIN tbl_Dogs d ON a.AnimalID = d.AnimalID
            LEFT JOIN tbl_Cats c ON a.AnimalID = c.AnimalID
            WHERE a.Status = 'Available'
            AND a.IsArchived = 0
            ORDER BY a.CreatedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Animal animal = CreateAnimalFromReader(reader);

                            if (animal != null)
                                animals.Add(animal);
                        }
                    }
                }
            }

            return animals;
        }


        // Retrieve one animal using its ID.
        public Animal GetAnimalByID(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT a.AnimalID, a.Name, a.Species, a.Breed,
                           a.Age, a.Gender, a.Size, a.ActivityLevel,
                           a.Description, a.PhotoPath, a.Status,
                           a.CreatedAt, a.IsArchived,
                           d.TrainingStatus,
                           c.Temperament, c.IndoorPreference
                    FROM tbl_Animals a
                    LEFT JOIN tbl_Dogs d ON a.AnimalID = d.AnimalID
                    LEFT JOIN tbl_Cats c ON a.AnimalID = c.AnimalID
                    WHERE a.AnimalID = @AnimalID
                    AND a.IsArchived = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return CreateAnimalFromReader(reader);
                    }
                }
            }

            return null;
        }

        // Register a new animal with its subtype information.
        public int AddAnimal(Animal animal)
        {
            ValidateAnimalObject(animal);

            animal.Species = animal is Dog ? "Dog" : "Cat";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                            INSERT INTO tbl_Animals
                            (
                                Name, Species, Breed, Age, Gender,
                                Size, ActivityLevel, Description,
                                PhotoPath, Status, CreatedAt, IsArchived
                            )
                            VALUES
                            (
                                @Name, @Species, @Breed, @Age, @Gender,
                                @Size, @ActivityLevel, @Description,
                                @PhotoPath, @Status, @CreatedAt, @IsArchived
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int animalID;

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            AddAnimalParameters(command, animal);

                            command.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 20).Value =
                                "Available";

                            command.Parameters.Add(
                                "@CreatedAt", SqlDbType.DateTime2).Value =
                                DateTime.Now;

                            command.Parameters.Add(
                                "@IsArchived", SqlDbType.Bit).Value = false;

                            animalID = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        InsertSubtype(
                            animal, animalID, connection, transaction);

                        transaction.Commit();

                        animal.AnimalID = animalID;
                        animal.Status = "Available";
                        animal.CreatedAt = DateTime.Now;
                        animal.IsArchived = false;

                        return animalID;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Preserve the original exception.
                        }

                        throw;
                    }
                }
            }
        }

        // Insert the Dog or Cat subtype record.
        private void InsertSubtype(
            Animal animal,
            int animalID,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (animal is Dog dog)
            {
                string query = @"
                    INSERT INTO tbl_Dogs
                    (AnimalID, TrainingStatus)
                    VALUES
                    (@AnimalID, @TrainingStatus)";

                using (SqlCommand command =
                    new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    command.Parameters.Add(
                        "@TrainingStatus", SqlDbType.NVarChar, 50).Value =
                        string.IsNullOrWhiteSpace(dog.TrainingStatus)
                        ? (object)DBNull.Value
                        : dog.TrainingStatus.Trim();

                    command.ExecuteNonQuery();
                }
            }
            else if (animal is Cat cat)
            {
                string query = @"
                    INSERT INTO tbl_Cats
                    (AnimalID, Temperament, IndoorPreference)
                    VALUES
                    (@AnimalID, @Temperament, @IndoorPreference)";

                using (SqlCommand command =
                    new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    command.Parameters.Add(
                        "@Temperament", SqlDbType.NVarChar, 80).Value =
                        string.IsNullOrWhiteSpace(cat.Temperament)
                        ? (object)DBNull.Value
                        : cat.Temperament.Trim();

                    command.Parameters.Add(
                        "@IndoorPreference", SqlDbType.Bit).Value =
                        cat.IndoorPreference.HasValue
                        ? (object)cat.IndoorPreference.Value
                        : DBNull.Value;

                    command.ExecuteNonQuery();
                }
            }
        }

        // Mark an available animal as adopted.
        public bool MarkAnimalAsAdopted(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                return MarkAnimalAsAdopted(
                    animalID, connection, null);
            }
        }

        // Mark an animal as adopted using an existing transaction.
        public bool MarkAnimalAsAdopted(
            int animalID,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            string query = @"
                UPDATE tbl_Animals
                SET Status = 'Adopted'
                WHERE AnimalID = @AnimalID
                AND Status = 'Available'
                AND IsArchived = 0";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add(
                    "@AnimalID", SqlDbType.Int).Value = animalID;

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Archive an animal that is still available.
        public bool ArchiveAnimal(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE tbl_Animals
                    SET IsArchived = 1
                    WHERE AnimalID = @AnimalID
                    AND Status = 'Available'
                    AND IsArchived = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Update animal information and subtype information.
        public bool UpdateAnimal(Animal animal)
        {
            ValidateAnimalObject(animal);

            if (animal.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            animal.Species = animal is Dog ? "Dog" : "Cat";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                            UPDATE tbl_Animals
                            SET Name = @Name,
                                Species = @Species,
                                Breed = @Breed,
                                Age = @Age,
                                Gender = @Gender,
                                Size = @Size,
                                ActivityLevel = @ActivityLevel,
                                Description = @Description,
                                PhotoPath = @PhotoPath
                            WHERE AnimalID = @AnimalID
                            AND IsArchived = 0
                            AND Status = 'Available'";

                        int affectedRows;

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            AddAnimalParameters(command, animal);

                            command.Parameters.Add(
                                "@AnimalID", SqlDbType.Int).Value =
                                animal.AnimalID;

                            affectedRows = command.ExecuteNonQuery();
                        }

                        if (affectedRows == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        UpdateSubtype(
                            animal, connection, transaction);

                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Preserve the original exception.
                        }

                        throw;
                    }
                }
            }
        }

        // Update the Dog or Cat subtype record.
        private void UpdateSubtype(
            Animal animal,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query;

            if (animal is Dog dog)
            {
                query = @"
                    UPDATE tbl_Dogs
                    SET TrainingStatus = @TrainingStatus
                    WHERE AnimalID = @AnimalID";

                using (SqlCommand command =
                    new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add(
                        "@TrainingStatus", SqlDbType.NVarChar, 50).Value =
                        string.IsNullOrWhiteSpace(dog.TrainingStatus)
                        ? (object)DBNull.Value
                        : dog.TrainingStatus.Trim();

                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value =
                        animal.AnimalID;

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException(
                            "Dog subtype record was not found.");
                    }
                }
            }
            else if (animal is Cat cat)
            {
                query = @"
                    UPDATE tbl_Cats
                    SET Temperament = @Temperament,
                        IndoorPreference = @IndoorPreference
                    WHERE AnimalID = @AnimalID";

                using (SqlCommand command =
                    new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add(
                        "@Temperament", SqlDbType.NVarChar, 80).Value =
                        string.IsNullOrWhiteSpace(cat.Temperament)
                        ? (object)DBNull.Value
                        : cat.Temperament.Trim();

                    command.Parameters.Add(
                        "@IndoorPreference", SqlDbType.Bit).Value =
                        cat.IndoorPreference.HasValue
                        ? (object)cat.IndoorPreference.Value
                        : DBNull.Value;

                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value =
                        animal.AnimalID;

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException(
                            "Cat subtype record was not found.");
                    }
                }
            }
        }

        // Validate the animal object type.
        private void ValidateAnimalObject(Animal animal)
        {
            if (animal == null)
                throw new ArgumentNullException(nameof(animal));

            if (!(animal is Dog) && !(animal is Cat))
            {
                throw new ArgumentException(
                    "Only Dog and Cat animals are supported.");
            }
        }

        // Shared parameters for common animal columns.
        private void AddAnimalParameters(
            SqlCommand command,
            Animal animal)
        {
            command.Parameters.Add(
                "@Name", SqlDbType.NVarChar, 80).Value =
                animal.Name;

            command.Parameters.Add(
                "@Species", SqlDbType.NVarChar, 20).Value =
                animal.Species;

            command.Parameters.Add(
                "@Breed", SqlDbType.NVarChar, 80).Value =
                string.IsNullOrWhiteSpace(animal.Breed)
                ? (object)DBNull.Value
                : animal.Breed.Trim();

            command.Parameters.Add(
                "@Age", SqlDbType.Int).Value = animal.Age;

            command.Parameters.Add(
                "@Gender", SqlDbType.NVarChar, 20).Value =
                animal.Gender;

            command.Parameters.Add(
                "@Size", SqlDbType.NVarChar, 20).Value =
                animal.Size;

            command.Parameters.Add(
                "@ActivityLevel", SqlDbType.NVarChar, 20).Value =
                animal.ActivityLevel;

            command.Parameters.Add(
                "@Description", SqlDbType.NVarChar, 1000).Value =
                string.IsNullOrWhiteSpace(animal.Description)
                ? (object)DBNull.Value
                : animal.Description.Trim();

            command.Parameters.Add(
                "@PhotoPath", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(animal.PhotoPath)
                ? (object)DBNull.Value
                : animal.PhotoPath.Trim();
        }

        // Convert database records into Dog or Cat objects.
        private Animal CreateAnimalFromReader(SqlDataReader reader)
        {
            string species = reader["Species"].ToString();

            Animal animal;

            if (species.Equals(
                "Dog", StringComparison.OrdinalIgnoreCase))
            {
                Dog dog = new Dog();

                dog.TrainingStatus =
                    reader["TrainingStatus"] == DBNull.Value
                    ? ""
                    : reader["TrainingStatus"].ToString();

                animal = dog;
            }
            else if (species.Equals(
                "Cat", StringComparison.OrdinalIgnoreCase))
            {
                Cat cat = new Cat();

                cat.Temperament =
                    reader["Temperament"] == DBNull.Value
                    ? ""
                    : reader["Temperament"].ToString();

                cat.IndoorPreference =
                    reader["IndoorPreference"] == DBNull.Value
                    ? (bool?)null
                    : Convert.ToBoolean(reader["IndoorPreference"]);

                animal = cat;
            }
            else
            {
                return null;
            }

            animal.AnimalID =
                Convert.ToInt32(reader["AnimalID"]);

            animal.Name = reader["Name"].ToString();
            animal.Species = species;

            animal.Breed =
                reader["Breed"] == DBNull.Value
                ? ""
                : reader["Breed"].ToString();

            animal.Age = Convert.ToInt32(reader["Age"]);
            animal.Gender = reader["Gender"].ToString();
            animal.Size = reader["Size"].ToString();
            animal.ActivityLevel = reader["ActivityLevel"].ToString();

            animal.Description =
                reader["Description"] == DBNull.Value
                ? ""
                : reader["Description"].ToString();

            animal.PhotoPath =
                reader["PhotoPath"] == DBNull.Value
                ? ""
                : reader["PhotoPath"].ToString();

            animal.Status = reader["Status"].ToString();

            animal.CreatedAt =
                Convert.ToDateTime(reader["CreatedAt"]);

            animal.IsArchived =
                Convert.ToBoolean(reader["IsArchived"]);

            return animal;
        }
    }
}
