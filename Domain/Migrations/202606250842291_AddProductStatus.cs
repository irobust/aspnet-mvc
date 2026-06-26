namespace Domain.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProductStatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products2", "Status", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products2", "Status");
        }
    }
}
