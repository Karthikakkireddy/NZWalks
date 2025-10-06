using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalksAPI.Migrations
{
    /// <inheritdoc />
    public partial class initialMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Difficulties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Difficulties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    RegionImageURL = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Walks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    LengthInKm = table.Column<double>(type: "REAL", nullable: false),
                    WalkImageURL = table.Column<string>(type: "TEXT", nullable: true),
                    DifficultyID = table.Column<Guid>(type: "TEXT", nullable: false),
                    RegionId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Walks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Walks_Difficulties_DifficultyID",
                        column: x => x.DifficultyID,
                        principalTable: "Difficulties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Walks_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("409aa09a-eaf5-4b00-b0cf-80191172f07f"), "Medium" },
                    { new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), "Easy" },
                    { new Guid("b99ec43f-b784-4b19-9a59-f0a311def8aa"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageURL" },
                values: new object[,]
                {
                    { new Guid("14ceba71-4b51-4777-9b17-46602cf66153"), "BOP", "Bay Of Plenty", null },
                    { new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"), "NTL", "Northland", null },
                    { new Guid("906cb139-415a-4bbb-a174-1a1faf9fb1f6"), "NSN", "Nelson", "https://images.pexels.com/photos/13918194/pexels-photo-13918194.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1" },
                    { new Guid("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"), "WGN", "Wellington", "https://images.pexels.com/photos/4350631/pexels-photo-4350631.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1" },
                    { new Guid("f077a22e-4248-4bf6-b564-c7cf4e250263"), "STL", "Southland", null },
                    { new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"), "AKL", "Auckland", "https://images.pexels.com/photos/5169056/pexels-photo-5169056.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1" }
                });

            migrationBuilder.InsertData(
                table: "Walks",
                columns: new[] { "Id", "Description", "DifficultyID", "LengthInKm", "Name", "RegionId", "WalkImageURL" },
                values: new object[,]
                {
                    { new Guid("1a1f9add-47f0-6e65-3542-a116ce5b06de"), "Walk to the beautiful waterfall", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 0.90000000000000002, "Karekare Falls Track", new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"), null },
                    { new Guid("2b2fabde-5811-7f76-4653-b227df6c17ef"), "Stunning coastal views", new Guid("409aa09a-eaf5-4b00-b0cf-80191172f07f"), 4.7999999999999998, "Tutukaka Headland Walkway", new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"), null },
                    { new Guid("3c30ccef-6a22-8077-5764-c338f07d28f0"), "Steep climb to the summit with ocean views", new Guid("b99ec43f-b784-4b19-9a59-f0a311def8aa"), 3.2000000000000002, "Mount Maunganui Summit Track", new Guid("14ceba71-4b51-4777-9b17-46602cf66153"), null },
                    { new Guid("a1d3d9f1-7b2a-4a99-9b36-ef0a12f05a12"), "Short walk to the summit of Mount Eden", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 2.1000000000000001, "Mount Eden Summit Track", new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"), null },
                    { new Guid("a7a934f7-e18a-100f-df9c-445068f5c078"), "Rainforest and waterfall hike", new Guid("b99ec43f-b784-4b19-9a59-f0a311def8aa"), 7.4000000000000004, "Waitakere Ranges Track", new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"), null },
                    { new Guid("b2d4e0f2-8c3b-5baa-8a47-ff1b13f06b23"), "Coastal walk with stunning views", new Guid("409aa09a-eaf5-4b00-b0cf-80191172f07f"), 10.5, "Cape Reinga Coastal Walkway", new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"), null },
                    { new Guid("b8ba45f8-f29b-2110-e0ad-55617906d189"), "Walk to the scenic waterfall", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 1.2, "Whangarei Falls Walk", new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"), null },
                    { new Guid("c3e5f1f3-9d4c-6cbb-9b58-001c24f17c34"), "Hike through historic Maori sites", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 4.2000000000000002, "Papamoa Hills Regional Park Track", new Guid("14ceba71-4b51-4777-9b17-46602cf66153"), null },
                    { new Guid("c9cb56f9-03ac-3221-f1be-66728a17e29a"), "Native forest and coastal views", new Guid("409aa09a-eaf5-4b00-b0cf-80191172f07f"), 2.8999999999999999, "Ohope Scenic Reserve Walk", new Guid("14ceba71-4b51-4777-9b17-46602cf66153"), null },
                    { new Guid("d4f601f4-ae5d-7dcc-ac69-112d35f28d45"), "Loop track with coastal views", new Guid("409aa09a-eaf5-4b00-b0cf-80191172f07f"), 6.0, "Makara Walkway", new Guid("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"), null },
                    { new Guid("dadc67fa-14bd-4332-021f-77839b28f3ab"), "Rugged coastline and seal colony", new Guid("b99ec43f-b784-4b19-9a59-f0a311def8aa"), 8.0, "Red Rocks Coastal Walk", new Guid("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"), null },
                    { new Guid("e5f712f5-bf6e-8edd-bd7a-223e46f39e56"), "Popular walk to scenic viewpoint", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 1.8, "Centre of New Zealand Walk", new Guid("906cb139-415a-4bbb-a174-1a1faf9fb1f6"), null },
                    { new Guid("ebed78fb-25ce-5443-1320-8894ac39f4bc"), "Walk along the river through Nelson", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 5.5, "Maitai River Walkway", new Guid("906cb139-415a-4bbb-a174-1a1faf9fb1f6"), null },
                    { new Guid("f6f823f6-d07f-9ffe-ce8b-334f57f4af67"), "Walk along the stunning beach", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 3.2999999999999998, "Oreti Beach Walk", new Guid("f077a22e-4248-4bf6-b564-c7cf4e250263"), null },
                    { new Guid("fcfe89fc-36df-6554-2431-9905bd4af5cd"), "Forest loop track near Invercargill", new Guid("4d0b81e1-8152-4d32-bca6-cdcbd3c3e08c"), 3.0, "Rimu Loop Track", new Guid("f077a22e-4248-4bf6-b564-c7cf4e250263"), null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Walks_DifficultyID",
                table: "Walks",
                column: "DifficultyID");

            migrationBuilder.CreateIndex(
                name: "IX_Walks_RegionId",
                table: "Walks",
                column: "RegionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Walks");

            migrationBuilder.DropTable(
                name: "Difficulties");

            migrationBuilder.DropTable(
                name: "Regions");
        }
    }
}
