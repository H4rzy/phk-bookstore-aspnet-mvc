namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateCartII : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Orders", "RecipientName", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Orders", "PhoneNumber", c => c.String(nullable: false, maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Orders", "PhoneNumber", c => c.String(maxLength: 20));
            AlterColumn("dbo.Orders", "RecipientName", c => c.String(maxLength: 100));
        }
    }
}
