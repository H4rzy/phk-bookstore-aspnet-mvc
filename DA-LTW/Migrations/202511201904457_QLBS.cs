namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QLBS : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Books", new[] { "CategoryID" });
            CreateTable(
                "dbo.Carts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BookID = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        UserId = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Books", t => t.BookID, cascadeDelete: true)
                .Index(t => t.BookID);
            
            CreateTable(
                "dbo.OrderDetails",
                c => new
                    {
                        OrderDetailId = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        BookID = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.OrderDetailId)
                .ForeignKey("dbo.Books", t => t.BookID, cascadeDelete: true)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId)
                .Index(t => t.BookID);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        OrderId = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false),
                        OrderDate = c.DateTime(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(nullable: false, maxLength: 50),
                        ShippingAddress = c.String(nullable: false, maxLength: 500),
                        RecipientName = c.String(maxLength: 100),
                        PhoneNumber = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.OrderId);
            
            AddColumn("dbo.Authors", "Biography", c => c.String(maxLength: 1000));
            AddColumn("dbo.Books", "Image", c => c.String(maxLength: 250));
            AddColumn("dbo.Books", "Description", c => c.String(maxLength: 2000));
            AddColumn("dbo.Books", "ISBN", c => c.String(maxLength: 30));
            AlterColumn("dbo.Authors", "Name", c => c.String(nullable: false, maxLength: 120));
            CreateIndex("dbo.Books", "CategoryId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OrderDetails", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.OrderDetails", "BookID", "dbo.Books");
            DropForeignKey("dbo.Carts", "BookID", "dbo.Books");
            DropIndex("dbo.OrderDetails", new[] { "BookID" });
            DropIndex("dbo.OrderDetails", new[] { "OrderId" });
            DropIndex("dbo.Carts", new[] { "BookID" });
            DropIndex("dbo.Books", new[] { "CategoryId" });
            AlterColumn("dbo.Authors", "Name", c => c.String(nullable: false));
            DropColumn("dbo.Books", "ISBN");
            DropColumn("dbo.Books", "Description");
            DropColumn("dbo.Books", "Image");
            DropColumn("dbo.Authors", "Biography");
            DropTable("dbo.Orders");
            DropTable("dbo.OrderDetails");
            DropTable("dbo.Carts");
            CreateIndex("dbo.Books", "CategoryID");
        }
    }
}
