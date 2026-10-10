using Microsoft.EntityFrameworkCore;
using NZWalksS.API.Models.Domain;

namespace NZWalksS.API.Data
{
    public class NZWalksDbContext: DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)//constructor
        {
                
        }


        public DbSet<Difficulty> Difficultyes { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed data for Difficulties
            //Easy, Medium, Hard

            var difficulties = new List<Difficulty>
            {
                new Difficulty()
                {
                    Id = Guid.Parse("b70a0309-d8b2-45f1-be24-019b03d025d5"),
                    Name = "Easy"
                },

                 new Difficulty()
                {
                    Id = Guid.Parse("b6e0652c-d883-44ea-a10f-3e2008fcb713"),
                    Name = "Medium"
                },

                  new Difficulty()
                {
                    Id = Guid.Parse("08485109-dc55-4401-a6e8-62506eb32306"),
                    Name = "Hard"
                }
            };

            // seed difficulties to the database
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // seed data for region
            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("9cff4236-a927-4a41-bba4-0214a60afebb"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImgUrl = "https://images"
                },

                 new Region
                {
                    Id = Guid.Parse("644c0845-86c6-4e88-9431-62390811a94b"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImgUrl = null
                },

                  new Region
                {
                    Id = Guid.Parse("4b97e935-4b41-45a6-b1ec-47c5a4a9a37e"),
                    Name = "Bay of Planty",
                    Code = "BOP",
                    RegionImgUrl = null
                },
                    new Region
                {
                    Id = Guid.Parse("d8836804-4a29-4b51-91b2-f15bcb773c16"),
                    Name = "wellington",
                    Code = "WGN",
                    RegionImgUrl = null
                },
                      new Region
                {
                    Id = Guid.Parse("949d74b6-3e6d-43d5-9fa8-4e5d41cfb496"),
                    Name = "SouthLand" ,
                    Code = "STL",
                    RegionImgUrl = null
                },
            };

            modelBuilder.Entity<Region>().HasData(regions);

        }
    }
}
