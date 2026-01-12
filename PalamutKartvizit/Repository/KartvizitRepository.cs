using Dapper;
using PalamutKartvizit.Models;
using System;
using System.Data;

namespace PalamutKartvizit.Repository
{
    public interface IKartvizitRepository
    {
        Task<KARTVZ> GetKartvizit(Guid id);
        //Task<KARTVZ> GetKartvizit();
    }
    public class KartvizitRepository : IKartvizitRepository

    {
        private readonly IDbConnection _db;

        public KartvizitRepository(IDbConnection db)
        {
            _db = db;
        }
        //public async Task<KARTVZ> GetKartvizit(Guid ID)
        //{
        //    IEnumerable<KARTVZ> query = await _db.QueryAsync<KARTVZ>("SELECT * FROM KARTVZ WITH(NOLOCK) WHERE GuidId = @ID", new { ID = ID });
        //    return query.FirstOrDefault();
        //}
        //public async Task<KARTVZ> GetKartvizit()
        //{
        //    string sql = @"SELECT TOP 1 * FROM KARTVZ WITH(NOLOCK)";
        //    var result = await _db.QueryFirstOrDefaultAsync<KARTVZ>(sql);
        //    return result;
        //}
        //public async Task<KARTVZ> GetKartvizit(Guid id)
        //{
        //    string sql = @"SELECT * FROM KARTVZ WITH(NOLOCK) WHERE GuidId = @ID";
        //    return await _db.QueryFirstOrDefaultAsync<KARTVZ>(sql, new { ID = id });
        //}
        public async Task<KARTVZ> GetKartvizit(Guid id)
        {
            string sql = @"SELECT * FROM KARTVZ WITH(NOLOCK) WHERE GuidId = @GuidId";
            return await _db.QueryFirstOrDefaultAsync<KARTVZ>(sql, new { GuidId = id });
        }
    } 
}
