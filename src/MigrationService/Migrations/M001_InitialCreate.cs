using FluentMigrator;

namespace MigrationService.Migrations;

[Migration(1)]
public class M001_InitialCreate : Migration
{
    public override void Up()
    {
        Create.Table("currency")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("char_code").AsString(10).NotNullable().Unique()
            .WithColumn("name").AsString(200).NotNullable()
            .WithColumn("rate").AsDecimal(18, 6).NotNullable()
            .WithColumn("nominal").AsInt32().NotNullable().WithDefaultValue(1);

        Create.Table("user")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable().Unique()
            .WithColumn("password_hash").AsString(200).NotNullable();

        Create.Table("user_favorite_currency")
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("currency_id").AsInt32().NotNullable();

        Create.PrimaryKey("pk_user_favorite_currency")
            .OnTable("user_favorite_currency")
            .Columns("user_id", "currency_id");

        Create.ForeignKey("fk_user_favorite_user")
            .FromTable("user_favorite_currency").ForeignColumn("user_id")
            .ToTable("user").PrimaryColumn("id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.ForeignKey("fk_user_favorite_currency")
            .FromTable("user_favorite_currency").ForeignColumn("currency_id")
            .ToTable("currency").PrimaryColumn("id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.Table("revoked_token")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("jti").AsString(200).NotNullable()
            .WithColumn("expires_at").AsDateTime().NotNullable();

        Create.Index("ix_revoked_token_jti")
            .OnTable("revoked_token")
            .OnColumn("jti");
    }

    public override void Down()
    {
        Delete.Table("user_favorite_currency");
        Delete.Table("revoked_token");
        Delete.Table("user");
        Delete.Table("currency");
    }
}
