
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class AdopterManagementService
    {
        private readonly AdopterManagementRepository _repository;
        private readonly AuthorizationService _authorizationService;

        public AdopterManagementService()
        {
            _repository = new AdopterManagementRepository();
            _authorizationService = new AuthorizationService();
        }

        public List<Adopter> GetAllAdopters()
        {
            _authorizationService.RequireAdmin();

            return _repository.GetAllAdopters();
        }
    }
}
