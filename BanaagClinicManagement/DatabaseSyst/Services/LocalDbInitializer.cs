using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Services
{
    public static class LocalDbInitializer
    {
        public static async Task EnsureDatabaseReadyAsync(string mdfPath)
        {
            bool mdfExists = File.Exists(mdfPath);

            await using var db = new AppDbContext();

            // If the .mdf file already exists on disk, check whether the database
            // is already attached/reachable before running migrations.
            if (mdfExists)
            {
                bool canConnect = await db.Database.CanConnectAsync();
                if (canConnect)
                {
                    await db.Database.MigrateAsync();
                    return;
                }
            }

            await db.Database.MigrateAsync();
        }
    }
}
