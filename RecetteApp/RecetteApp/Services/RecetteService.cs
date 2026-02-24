using RecetteApp.Repository;
using RecetteApp.DTOs;

namespace RecetteApp.Services
{
    public class RecetteService
    {
        private readonly RecetteRepository _repository;

        public RecetteService(RecetteRepository repository)
        {
            _repository = repository;
        }

        public List<RecetteShortDto> GetAllRecettes()
        {
            return _repository.GetAll();
        }

        public RecetteDetailDto? GetRecetteById(int id)
        {
            return _repository.GetById(id);
        }
    }
}