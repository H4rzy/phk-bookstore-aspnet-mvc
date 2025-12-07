namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nullablebookid : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Discounts", "BookID", "dbo.Books");
            DropIndex("dbo.Discounts", new[] { "BookID" });
            AlterColumn("dbo.Discounts", "BookID", c => c.Int());
            CreateIndex("dbo.Discounts", "BookID");
            AddForeignKey("dbo.Discounts", "BookID", "dbo.Books", "BookID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Discounts", "BookID", "dbo.Books");
            DropIndex("dbo.Discounts", new[] { "BookID" });
            AlterColumn("dbo.Discounts", "BookID", c => c.Int(nullable: false));
            CreateIndex("dbo.Discounts", "BookID");
            AddForeignKey("dbo.Discounts", "BookID", "dbo.Books", "BookID", cascadeDelete: true);
        }
    }
}
