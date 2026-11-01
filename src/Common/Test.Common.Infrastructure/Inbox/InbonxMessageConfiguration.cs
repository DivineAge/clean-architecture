
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Test.Common.Infrastructure.Inbox;

public sealed class InbonxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable("inbox_message");

        builder.HasKey(o => o.Id);


        builder.Property(o => o.Content).HasMaxLength(2000).HasColumnType("jsonb");
    }
}
