
using System;
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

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

        // Retrieve all available animals.
        public List<Animal> GetAvailableAnimals()
        {
            _authorizationService.RequireLogin();

            return _animalRepository.GetAvailableAnimals();
        }

        // Retrieve one animal using its ID.
        public Animal GetAnimalByID(int animalID)
        {
            _authorizationService.RequireLogin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _animalRepository.GetAnimalByID(animalID);
        }

        // Register a new animal.
        public int RegisterAnimal(Animal animal)
        {
            _authorizationService.RequireAdmin();

            ValidateAnimal(animal);

            animal.Species = animal is Dog ? "Dog" : "Cat";
            animal.Status = "Available";
            animal.IsArchived = false;
            animal.CreatedAt = DateTime.Now;

            return _animalRepository.AddAnimal(animal);
        }

        // Update existing animal information.
        public void UpdateAnimal(Animal animal)
        {
            _authorizationService.RequireAdmin();

            ValidateAnimal(animal);

            if (animal.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            animal.Species = animal is Dog ? "Dog" : "Cat";

            bool updated = _animalRepository.UpdateAnimal(animal);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Animal could not be updated. It may not exist, " +
                    "may already be adopted, or may be archived.");
            }
        }

        // Archive an available animal.
        public void ArchiveAnimal(int animalID)
        {
            _authorizationService.RequireAdmin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            bool archived = _animalRepository.ArchiveAnimal(animalID);

            if (!archived)
            {
                throw new InvalidOperationException(
                    "Animal could not be archived. It may not exist " +
                    "or may no longer be available.");
            }
        }

        // Validate animal information before saving.
        private void ValidateAnimal(Animal animal)
        {
            if (animal == null)
                throw new ArgumentNullException(nameof(animal));

            if (!(animal is Dog) && !(animal is Cat))
            {
                throw new ArgumentException(
                    "Only Dog and Cat animals are supported.");
            }

            if (string.IsNullOrWhiteSpace(animal.Name))
                throw new ArgumentException("Animal name is required.");

            if (animal.Name.Trim().Length > 80)
                throw new ArgumentException(
                    "Animal name cannot exceed 80 characters.");

            if (animal.Age < 0)
                throw new ArgumentException(
                    "Animal age cannot be negative.");

            if (string.IsNullOrWhiteSpace(animal.Gender))
                throw new ArgumentException("Animal gender is required.");

            if (animal.Gender.Trim().Length > 20)
                throw new ArgumentException(
                    "Gender cannot exceed 20 characters.");

            if (string.IsNullOrWhiteSpace(animal.Size))
                throw new ArgumentException("Animal size is required.");

            if (animal.Size.Trim().Length > 20)
                throw new ArgumentException(
                    "Animal size cannot exceed 20 characters.");

            if (string.IsNullOrWhiteSpace(animal.ActivityLevel))
                throw new ArgumentException(
                    "Animal activity level is required.");

            if (animal.ActivityLevel.Trim().Length > 20)
                throw new ArgumentException(
                    "Activity level cannot exceed 20 characters.");

            if (animal.Breed != null && animal.Breed.Trim().Length > 80)
                throw new ArgumentException(
                    "Breed cannot exceed 80 characters.");

            if (animal.Description != null &&
                animal.Description.Trim().Length > 1000)
            {
                throw new ArgumentException(
                    "Description cannot exceed 1000 characters.");
            }

            if (animal.PhotoPath != null &&
                animal.PhotoPath.Trim().Length > 500)
            {
                throw new ArgumentException(
                    "Photo path cannot exceed 500 characters.");
            }

            // Dog-specific validation.
            if (animal is Dog dog)
            {
                if (dog.TrainingStatus != null &&
                    dog.TrainingStatus.Trim().Length > 50)
                {
                    throw new ArgumentException(
                        "Training status cannot exceed 50 characters.");
                }

                dog.TrainingStatus = NormalizeOptional(
                    dog.TrainingStatus);
            }

            // Cat-specific validation.
            if (animal is Cat cat)
            {
                if (cat.Temperament != null &&
                    cat.Temperament.Trim().Length > 80)
                {
                    throw new ArgumentException(
                        "Temperament cannot exceed 80 characters.");
                }

                cat.Temperament = NormalizeOptional(
                    cat.Temperament);
            }

            // Normalize common fields.
            animal.Name = animal.Name.Trim();
            animal.Gender = animal.Gender.Trim();
            animal.Size = animal.Size.Trim();
            animal.ActivityLevel = animal.ActivityLevel.Trim();

            animal.Breed = NormalizeOptional(animal.Breed);
            animal.Description = NormalizeOptional(animal.Description);
            animal.PhotoPath = NormalizeOptional(animal.PhotoPath);
        }

        public List<Animal> GetAllAnimals()
        {
            _authorizationService.RequireAdmin();

            return _animalRepository.GetAllAnimals();
        }

        public Animal GetAnimalByIDForManagement(int animalID)
        {
            _authorizationService.RequireAdmin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _animalRepository.GetAnimalByIDForManagement(animalID);
        }

        // Convert blank optional strings into null.
        private string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
