namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorProductTypeToCategory : DbMigration
    {
        public override void Up()
        {
            // Step 1: Create ProductCategories table
            CreateTable(
                "dbo.ProductCategories",
                c => new
                    {
                        ProductCategoryId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.ProductCategoryId);
            
            // Step 2: Seed ProductCategories data (matching enum values 1-5)
            Sql(@"
                SET IDENTITY_INSERT dbo.ProductCategories ON;
                
                INSERT INTO dbo.ProductCategories (ProductCategoryId, Name)
                VALUES 
                    (1, N'Văn phòng phẩm'),
                    (2, N'Figure'),
                    (3, N'Bookmark'),
                    (4, N'Đồ chơi'),
                    (5, N'Khác');
                
                SET IDENTITY_INSERT dbo.ProductCategories OFF;
            ");
            
            // Step 3: Add ProductCategoryId column (nullable first)
            AddColumn("dbo.Products", "ProductCategoryId", c => c.Int());
            
            // Step 4: Migrate data from Type to ProductCategoryId
            Sql("UPDATE dbo.Products SET ProductCategoryId = Type");
            
            // Step 5: Make ProductCategoryId required
            AlterColumn("dbo.Products", "ProductCategoryId", c => c.Int(nullable: false));
            
            // Step 6: Create index and foreign key
            CreateIndex("dbo.Products", "ProductCategoryId");
            AddForeignKey("dbo.Products", "ProductCategoryId", "dbo.ProductCategories", "ProductCategoryId");
            
            // Step 7: Drop old Type column
            DropColumn("dbo.Products", "Type");
        }
        
        public override void Down()
        {
            // Reverse operations
            AddColumn("dbo.Products", "Type", c => c.Int(nullable: false));
            Sql("UPDATE dbo.Products SET Type = ProductCategoryId");
            
            DropForeignKey("dbo.Products", "ProductCategoryId", "dbo.ProductCategories");
            DropIndex("dbo.Products", new[] { "ProductCategoryId" });
            DropColumn("dbo.Products", "ProductCategoryId");
            DropTable("dbo.ProductCategories");
        }
    }
}
