using PalamutKartvizit.Models;
using PalamutKartvizit.Repository;

namespace PalamutKartvizit.Services
{
    public interface IKartvizitService
    {
         Task<KARTVZ> GetKartvizit(Guid id);
        //Task<KARTVZ> GetKartvizit();
    }
    public class KartvizitService : IKartvizitService
    {
        private readonly IKartvizitRepository _kartvizitRepository;
        public KartvizitService(IKartvizitRepository kartvizitRepository)
        {
            _kartvizitRepository = kartvizitRepository;
        }
        public async Task<KARTVZ> GetKartvizit(Guid id)
        {
            return await _kartvizitRepository.GetKartvizit(id);
        }
        //public async Task<KARTVZ> GetKartvizit()
        //{
        //    return await _kartvizitRepository.GetKartvizit();
        //}
    } 
}
