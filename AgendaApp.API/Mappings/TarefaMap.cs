using AgendaApp.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaApp.API.Mappings
{
    public class TarefaMap : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            builder.ToTable("TAREFA");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                .HasColumnName("ID")
                .HasColumnType("uniqueidentifier")
                .IsRequired();

            builder.Property(t => t.Nome)
                .HasColumnName("NOME")
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(t => t.DataHora)
                .HasColumnName("DATAHORA")
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(t => t.Prioridade)
                .HasColumnName("PRIORIDADE")
                .HasColumnType("int")
                .IsRequired();

            builder.Property(t => t.CategoriaId)
                .HasColumnName("CATEGORIAID")
                .HasColumnType("uniqueidentifier")
                .IsRequired();

            builder.HasOne(t => t.Categoria)
                .WithMany(c => c.Tarefas)
                .HasForeignKey(t => t.CategoriaId);
        }
    }
}
