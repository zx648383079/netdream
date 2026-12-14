using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetDream.Modules.Note.Entities;
using NetDream.Modules.Note.Repositories;

namespace NetDream.Modules.Note.Migrations
{
    public class TopicEntityTypeConfiguration : IEntityTypeConfiguration<TopicEntity>
    {
        public void Configure(EntityTypeBuilder<TopicEntity> builder)
        {
            builder.ToTable("note_topic", table => table.HasComment("±ãÇ©×¨À¸"));
            builder.HasKey(i => i.Id);
            builder.Property(table => table.Id).HasColumnName("id");
            builder.Property(table => table.Title).HasColumnName("title").HasMaxLength(200);
            builder.Property(table => table.Description).HasColumnName("description");
            builder.Property(table => table.UserId).HasColumnName("user_id");
            builder.Property(table => table.Status).HasColumnName("status").HasMaxLength(1).HasDefaultValue(NoteRepository.STATUS_VISIBLE).HasComment("·¢²¼×´Ì¬,");
            builder.Property(table => table.CreatedAt).HasColumnName("created_at");
        }
    }
}
