using Microsoft.EntityFrameworkCore;
using PacketLinkingManager.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PacketLinkingManager
{
    internal class AppDataContext : DbContext
    {
        public static string TEST;
        public static readonly string DBPath = Path.Combine(AppContext.BaseDirectory, "PLmanager.db");
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = $"Data Source={DBPath}";

            optionsBuilder.UseSqlite(connectionString);
        }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Library> Libraries => Set<Library>();
        public DbSet<LibraryFilename> Filenames => Set<LibraryFilename>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<Model.Version> Versions => Set<Model.Version>();
    }
}
