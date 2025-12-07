namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProductBrandTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProductBrands",
                c => new
                    {
                        BrandID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Image = c.String(maxLength: 500),
                        CreatedDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.BrandID);
            
            AddColumn("dbo.Products", "BrandID", c => c.Int());
            CreateIndex("dbo.Products", "BrandID");
            AddForeignKey("dbo.Products", "BrandID", "dbo.ProductBrands", "BrandID");
            DropColumn("dbo.Products", "Brand");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Products", "Brand", c => c.String(maxLength: 100));
            DropForeignKey("dbo.Products", "BrandID", "dbo.ProductBrands");
            DropIndex("dbo.Products", new[] { "BrandID" });
            DropColumn("dbo.Products", "BrandID");
            DropTable("dbo.ProductBrands");
        }
    }
}
