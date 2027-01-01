using Microsoft.EntityFrameworkCore;
using Sep2026_NL_DI.DataAccess.AppDbContextModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sep2026_NL_DI.Domain.Features.StoreFeature;


// Ctrl + R + I 
public class StoreService : IStoreService
{
    private readonly AppDbContext _db;

    public StoreService(AppDbContext db)
    {
        _db = db;
    }

    //public StoreService()
    //{
    //    _db = new AppDbContext();
    //}

    public async Task<List<TblKhstore>> storeList()
    {
        // in 'await' ctrol+. then 'made method async'
        List<TblKhstore> lst = await _db.TblKhstores
            .AsNoTracking()
            .ToListAsync(); // .ToListAsync() from EFCore

        return lst;

    }
}

