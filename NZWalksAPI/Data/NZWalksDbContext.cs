using Microsoft.EntityFrameworkCore;
using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions) 
        {
                
        }


        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }

        public DbSet<Walk> Walks { get; set; }

        public DbSet<ImageModel> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed the data for difficulties
            // Easy ,Medium and hard 

            var difficulties = new List<Difficulty>()
            {
               new Difficulty()
               {
                   Id= Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   Name="Easy"
               },
               new Difficulty()
               {
                   Id= Guid.Parse("409aa09a-eaf5-4b00-b0cf-80191172f07f"),
                   Name="Medium"
               },
               new Difficulty()
               {
                   Id= Guid.Parse("b99ec43f-b784-4b19-9a59-f0a311def8aa"),
                   Name="Hard"
               }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // Seed data for Regions
            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageURL = "https://images.pexels.com/photos/5169056/pexels-photo-5169056.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Region
                {
                    Id = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"),
                    Name = "Northland",
                    Code = "NTL",
                    RegionImageURL = null
                },
                new Region
                {
                    Id = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153"),
                    Name = "Bay Of Plenty",
                    Code = "BOP",
                    RegionImageURL = null
                },
                new Region
                {
                    Id = Guid.Parse("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"),
                    Name = "Wellington",
                    Code = "WGN",
                    RegionImageURL = "https://images.pexels.com/photos/4350631/pexels-photo-4350631.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Region
                {
                    Id = Guid.Parse("906cb139-415a-4bbb-a174-1a1faf9fb1f6"),
                    Name = "Nelson",
                    Code = "NSN",
                    RegionImageURL = "https://images.pexels.com/photos/13918194/pexels-photo-13918194.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Region
                {
                    Id = Guid.Parse("f077a22e-4248-4bf6-b564-c7cf4e250263"),
                    Name = "Southland",
                    Code = "STL",
                    RegionImageURL = null
                },
            };

            // Seed regions to the database
            modelBuilder.Entity<Region>().HasData(regions);



            var walks = new List<Walk>
            {
               new Walk
               {
                   Id = Guid.Parse("a1d3d9f1-7b2a-4a99-9b36-ef0a12f05a12"),
                   Name = "Mount Eden Summit Track",
                   Description = "Short walk to the summit of Mount Eden",
                   LengthInKm = 2.1,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), // Easy
                   RegionId = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6") // Auckland
               },
               new Walk
               {
                   Id = Guid.Parse("b2d4e0f2-8c3b-5baa-8a47-ff1b13f06b23"),
                   Name = "Cape Reinga Coastal Walkway",
                   Description = "Coastal walk with stunning views",
                   LengthInKm = 10.5,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("409aa09a-eaf5-4b00-b0cf-80191172f07f"), // Medium
                   RegionId = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81") // Northland
               },
               new Walk
               {
                   Id = Guid.Parse("c3e5f1f3-9d4c-6cbb-9b58-001c24f17c34"),
                   Name = "Papamoa Hills Regional Park Track",
                   Description = "Hike through historic Maori sites",
                   LengthInKm = 4.2,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153") // Bay Of Plenty
               },
               new Walk
               {
                   Id = Guid.Parse("d4f601f4-ae5d-7dcc-ac69-112d35f28d45"),
                   Name = "Makara Walkway",
                   Description = "Loop track with coastal views",
                   LengthInKm = 6.0,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("409aa09a-eaf5-4b00-b0cf-80191172f07f"),
                   RegionId = Guid.Parse("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de") // Wellington
               },
               new Walk
               {
                   Id = Guid.Parse("e5f712f5-bf6e-8edd-bd7a-223e46f39e56"),
                   Name = "Centre of New Zealand Walk",
                   Description = "Popular walk to scenic viewpoint",
                   LengthInKm = 1.8,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("906cb139-415a-4bbb-a174-1a1faf9fb1f6") // Nelson
               },
               new Walk
               {
                   Id = Guid.Parse("f6f823f6-d07f-9ffe-ce8b-334f57f4af67"),
                   Name = "Oreti Beach Walk",
                   Description = "Walk along the stunning beach",
                   LengthInKm = 3.3,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("f077a22e-4248-4bf6-b564-c7cf4e250263") // Southland
               },
               new Walk
               {
                   Id = Guid.Parse("a7a934f7-e18a-100f-df9c-445068f5c078"),
                   Name = "Waitakere Ranges Track",
                   Description = "Rainforest and waterfall hike",
                   LengthInKm = 7.4,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("b99ec43f-b784-4b19-9a59-f0a311def8aa"), // Hard
                   RegionId = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6")
               },
               new Walk
               {
                   Id = Guid.Parse("b8ba45f8-f29b-2110-e0ad-55617906d189"),
                   Name = "Whangarei Falls Walk",
                   Description = "Walk to the scenic waterfall",
                   LengthInKm = 1.2,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81")
               },
               new Walk
               {
                   Id = Guid.Parse("c9cb56f9-03ac-3221-f1be-66728a17e29a"),
                   Name = "Ohope Scenic Reserve Walk",
                   Description = "Native forest and coastal views",
                   LengthInKm = 2.9,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("409aa09a-eaf5-4b00-b0cf-80191172f07f"),
                   RegionId = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153")
               },
               new Walk
               {
                   Id = Guid.Parse("dadc67fa-14bd-4332-021f-77839b28f3ab"),
                   Name = "Red Rocks Coastal Walk",
                   Description = "Rugged coastline and seal colony",
                   LengthInKm = 8.0,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("b99ec43f-b784-4b19-9a59-f0a311def8aa"),
                   RegionId = Guid.Parse("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de")
               },
               new Walk
               {
                   Id = Guid.Parse("ebed78fb-25ce-5443-1320-8894ac39f4bc"),
                   Name = "Maitai River Walkway",
                   Description = "Walk along the river through Nelson",
                   LengthInKm = 5.5,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("906cb139-415a-4bbb-a174-1a1faf9fb1f6")
               },
               new Walk
               {
                   Id = Guid.Parse("fcfe89fc-36df-6554-2431-9905bd4af5cd"),
                   Name = "Rimu Loop Track",
                   Description = "Forest loop track near Invercargill",
                   LengthInKm = 3.0,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("f077a22e-4248-4bf6-b564-c7cf4e250263")
               },
               new Walk
               {
                   Id = Guid.Parse("1a1f9add-47f0-6e65-3542-a116ce5b06de"),
                   Name = "Karekare Falls Track",
                   Description = "Walk to the beautiful waterfall",
                   LengthInKm = 0.9,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"),
                   RegionId = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6")
               },
               new Walk
               {
                   Id = Guid.Parse("2b2fabde-5811-7f76-4653-b227df6c17ef"),
                   Name = "Tutukaka Headland Walkway",
                   Description = "Stunning coastal views",
                   LengthInKm = 4.8,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("409aa09a-eaf5-4b00-b0cf-80191172f07f"),
                   RegionId = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81")
               },
               new Walk
               {
                   Id = Guid.Parse("3c30ccef-6a22-8077-5764-c338f07d28f0"),
                   Name = "Mount Maunganui Summit Track",
                   Description = "Steep climb to the summit with ocean views",
                   LengthInKm = 3.2,
                   WalkImageURL = null,
                   DifficultyID = Guid.Parse("b99ec43f-b784-4b19-9a59-f0a311def8aa"),
                   RegionId = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153")
               }
            };
            // Seed Walks to the database
            modelBuilder.Entity<Walk>().HasData(walks);
        
        }
    }
}
