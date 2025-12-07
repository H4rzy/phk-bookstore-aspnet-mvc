namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProductSupportToCart : DbMigration
    {
        public override void Up()
        {
            // Modify Carts table
            DropForeignKey("dbo.Carts", "BookID", "dbo.Books");
            DropIndex("dbo.Carts", new[] { "BookID" });
            AlterColumn("dbo.Carts", "BookID", c => c.Int());
            AddColumn("dbo.Carts", "ProductID", c => c.Int());
            CreateIndex("dbo.Carts", "BookID");
            CreateIndex("dbo.Carts", "ProductID");
            AddForeignKey("dbo.Carts", "BookID", "dbo.Books", "BookID");
            AddForeignKey("dbo.Carts", "ProductID", "dbo.Products", "ProductID");
            
            // Modify OrderDetails table
            DropForeignKey("dbo.OrderDetails", "BookID", "dbo.Books");
            DropIndex("dbo.OrderDetails", new[] { "BookID" });
            AlterColumn("dbo.OrderDetails", "BookID", c => c.Int());
            AddColumn("dbo.OrderDetails", "ProductID", c => c.Int());
            CreateIndex("dbo.OrderDetails", "BookID");
            CreateIndex("dbo.OrderDetails", "ProductID");
            AddForeignKey("dbo.OrderDetails", "BookID", "dbo.Books", "BookID");
            AddForeignKey("dbo.OrderDetails", "ProductID", "dbo.Products", "ProductID");
        }
        
        public override void Down()
        {
            // Rollback OrderDetails table
            DropForeignKey("dbo.OrderDetails", "ProductID", "dbo.Products");
            DropForeignKey("dbo.OrderDetails", "BookID", "dbo.Books");
            DropIndex("dbo.OrderDetails", new[] { "ProductID" });
            DropIndex("dbo.OrderDetails", new[] { "BookID" });
            DropColumn("dbo.OrderDetails", "ProductID");
            AlterColumn("dbo.OrderDetails", "BookID", c => c.Int(nullable: false));
            CreateIndex("dbo.OrderDetails", "BookID");
            AddForeignKey("dbo.OrderDetails", "BookID", "dbo.Books", "BookID", cascadeDelete: true);
            
            // Rollback Carts table
            DropForeignKey("dbo.Carts", "ProductID", "dbo.Products");
            DropForeignKey("dbo.Carts", "BookID", "dbo.Books");
            DropIndex("dbo.Carts", new[] { "ProductID" });
            DropIndex("dbo.Carts", new[] { "BookID" });
            DropColumn("dbo.Carts", "ProductID");
            AlterColumn("dbo.Carts", "BookID", c => c.Int(nullable: false));
            CreateIndex("dbo.Carts", "BookID");
            AddForeignKey("dbo.Carts", "BookID", "dbo.Books", "BookID", cascadeDelete: true);
        }
    }
}
