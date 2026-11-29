
using System;
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using PawFect_Match.Helpers;

namespace PawFect_Match.Services
{
    public class AnimalService
    {
        private readonly AnimalRepository _animalRepository;
        private readonly AuthorizationService _authorizationService;

        public AnimalService()
        {
            _animalRepository = new AnimalRepository();
            _authorizationService = new AuthorizationService();
        }

        // Retrieve all available animals
        public List<Animal> GetAvailableAnimals()
        {
            _authorizationService.RequireLogin();

            return _animalRepository.GetAvailableAnimals();
        }

        // Retrieve one animal
        public Animal GetAnimalByID(int animalID)
        {
            _authorizationService.RequireLogin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _animalRepository.GetAnimalByID(animalID);
        }

        // Validate an animal before registration or updating
        public void ValidateAnimal(Animal animal)
        {
            if (animal == null)
                throw new ArgumentNullException(nameof(animal));

            if (string.IsNullOrWhiteSpace(animal.Name))
                throw new ArgumentException("Animal name is required.");

            if (string.IsNullOrWhiteSpace(animal.Breed))
                throw new ArgumentException("Animal breed is required.");

            if (animal.Age < 0)
                throw new ArgumentException(
                    "Animal age cannot be negative.");

            if (string.IsNullOrWhiteSpace(animal.Gender))
                throw new ArgumentException("Animal gender is required.");

            if (string.IsNullOrWhiteSpace(animal.Size))
                throw new ArgumentException("Animal size is required.");

            if (string.IsNullOrWhiteSpace(animal.ActivityLevel))
                throw new ArgumentException("Activity level is required.");

            if (string.IsNullOrWhiteSpace(animal.Description))
                throw new ArgumentException(
                    "Animal description is required.");

            // Validate Dog-specific information
            if (animal is Dog dog)
            {
                if (!string.Equals(
                    animal.Species, "Dog",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "A Dog object must have the species 'Dog'.");
                }

                if (string.IsNullOrWhiteSpace(dog.TrainingStatus))
                {
                    throw new ArgumentException(
                        "Dog training status is required.");
                }

                dog.TrainingStatus = dog.TrainingStatus.Trim();
                animal.Species = "Dog";
            }

            // Validate Cat-specific information
            else if (animal is Cat cat)
            {
                if (!string.Equals(
                    animal.Species, "Cat",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "A Cat object must have the species 'Cat'.");
                }

                if (string.IsNullOrWhiteSpace(cat.Temperament))
                {
                    throw new ArgumentException(
                        "Cat temperament is required.");
                }

                cat.Temperament = cat.Temperament.Trim();
                animal.Species = "Cat";
            }
            else
            {
                throw new ArgumentException(
                    "Only Dog and Cat animals are supported.");
            }

            // Trim common text fields
            animal.Name = animal.Name.Trim();
            animal.Breed = animal.Breed.Trim();
            animal.Gender = animal.Gender.Trim();
            animal.Size = animal.Size.Trim();
            animal.ActivityLevel = animal.ActivityLevel.Trim();
            animal.Description = animal.Description.Trim();

            if (!string.IsNullOrWhiteSpace(animal.PhotoPath))
                animal.PhotoPath = animal.PhotoPath.Trim();
        }

        // Register a new animal
        public int RegisterAnimal(Animal animal)
        {
            _authorizationService.RequireAdmin();

            ValidateAnimal(animal);

            animal.Status = "Available";
            animal.IsArchived = false;
            animal.CreatedAt = DateTime.Now;

            return _animalRepository.AddAnimal(animal);
        }

        // Archive an animal
        public bool ArchiveAnimal(int animalID)
        {
            _authorizationService.RequireAdmin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            bool archived =
                _animalRepository.ArchiveAnimal(animalID);

            if (!archived)
            {
                throw new InvalidOperationException(
                    "Animal could not be archived. It may not exist, " +
                    "may already be archived, or may no longer be available.");
            }

            return true;
        }

        // Update animal information
        public bool UpdateAnimal(Animal animal)
        {
            _authorizationService.RequireAdmin();

            ValidateAnimal(animal);

            if (animal.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            bool updated =
                _animalRepository.UpdateAnimal(animal);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Animal could not be updated. It may not exist, " +
                    "may be archived, or may no longer be available.");
            }

            return true;
        }
    }
}
