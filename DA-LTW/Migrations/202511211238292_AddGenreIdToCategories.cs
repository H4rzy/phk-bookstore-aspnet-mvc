namespace DA_LTW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGenreIdToCategories : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Categories", "GenreId");
            AddForeignKey("dbo.Categories", "GenreId", "dbo.BookGenres", "GenreId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Categories", "GenreId", "dbo.BookGenres");
            DropIndex("dbo.Categories", new[] { "GenreId" });
            DropColumn("dbo.Categories", "GenreId");
        }
    }
}
