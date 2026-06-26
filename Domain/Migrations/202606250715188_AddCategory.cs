namespace Domain.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCategory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Products2", "Category_Id", c => c.Int());
            CreateIndex("dbo.Products2", "Category_Id");
            AddForeignKey("dbo.Products2", "Category_Id", "dbo.Categories", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Products2", "Category_Id", "dbo.Categories");
            DropIndex("dbo.Products2", new[] { "Category_Id" });
            DropColumn("dbo.Products2", "Category_Id");
            DropTable("dbo.Categories");
        }
    }
}
