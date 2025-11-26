using Microsoft.EntityFrameworkCore;

namespace TestProject.Database;

[EntityTypeConfiguration(typeof(TestEntityTypeConfiguration))]
public class TestEntity
{
    public long Id { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public required string Value { get; set; }
}

public class TestEntityTypeConfiguration : IEntityTypeConfiguration<TestEntity>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TestEntity> builder)
    {
        builder.ToTable("test", "public");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .IsRequired()
            .UseIdentityAlwaysColumn();
        builder.Property(e => e.Timestamp)
            .HasColumnName("timestamp")
            .HasDefaultValueSql("now()")
            .IsRequired();
        builder.Property(e => e.Value)
            .HasColumnName("value")
            .IsRequired()
            .HasMaxLength(1000);
    }
}