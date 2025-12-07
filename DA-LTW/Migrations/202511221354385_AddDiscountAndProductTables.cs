namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDiscountAndProductTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Discounts",
                c => new
                    {
                        DiscountID = c.Int(nullable: false, identity: true),
                        BookID = c.Int(nullable: false),
                        DiscountPercent = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.DiscountID)
                .ForeignKey("dbo.Books", t => t.BookID, cascadeDelete: true)
                .Index(t => t.BookID);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        ProductID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        Type = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Image = c.String(maxLength: 500),
                        Description = c.String(maxLength: 2000),
                        Stock = c.Int(nullable: false),
                        Brand = c.String(maxLength: 100),
                        CreatedDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        DiscountPercent = c.Int(),
                    })
                .PrimaryKey(t => t.ProductID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Discounts", "BookID", "dbo.Books");
            DropIndex("dbo.Discounts", new[] { "BookID" });
            DropTable("dbo.Products");
            DropTable("dbo.Discounts");
        }
    }
}
