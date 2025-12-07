namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateCart : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Carts", "BookID", "dbo.Books");
            DropForeignKey("dbo.OrderDetails", "BookID", "dbo.Books");
            DropIndex("dbo.Carts", new[] { "BookID" });
            DropIndex("dbo.OrderDetails", new[] { "BookID" });
            AddColumn("dbo.Carts", "ProductID", c => c.Int());
            AddColumn("dbo.OrderDetails", "ProductID", c => c.Int());
            AlterColumn("dbo.Carts", "BookID", c => c.Int());
            AlterColumn("dbo.OrderDetails", "BookID", c => c.Int());
            CreateIndex("dbo.Carts", "BookID");
            CreateIndex("dbo.Carts", "ProductID");
            CreateIndex("dbo.OrderDetails", "BookID");
            CreateIndex("dbo.OrderDetails", "ProductID");
            AddForeignKey("dbo.Carts", "ProductID", "dbo.Products", "ProductID");
            AddForeignKey("dbo.OrderDetails", "ProductID", "dbo.Products", "ProductID");
            AddForeignKey("dbo.Carts", "BookID", "dbo.Books", "BookID");
            AddForeignKey("dbo.OrderDetails", "BookID", "dbo.Books", "BookID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OrderDetails", "BookID", "dbo.Books");
            DropForeignKey("dbo.Carts", "BookID", "dbo.Books");
            DropForeignKey("dbo.OrderDetails", "ProductID", "dbo.Products");
            DropForeignKey("dbo.Carts", "ProductID", "dbo.Products");
            DropIndex("dbo.OrderDetails", new[] { "ProductID" });
            DropIndex("dbo.OrderDetails", new[] { "BookID" });
            DropIndex("dbo.Carts", new[] { "ProductID" });
            DropIndex("dbo.Carts", new[] { "BookID" });
            AlterColumn("dbo.OrderDetails", "BookID", c => c.Int(nullable: false));
            AlterColumn("dbo.Carts", "BookID", c => c.Int(nullable: false));
            DropColumn("dbo.OrderDetails", "ProductID");
            DropColumn("dbo.Carts", "ProductID");
            CreateIndex("dbo.OrderDetails", "BookID");
            CreateIndex("dbo.Carts", "BookID");
            AddForeignKey("dbo.OrderDetails", "BookID", "dbo.Books", "BookID", cascadeDelete: true);
            AddForeignKey("dbo.Carts", "BookID", "dbo.Books", "BookID", cascadeDelete: true);
        }
    }
}
