
using Academia.Models;
using Microsoft.EntityFrameworkCore;

namespace Academia.Data;

public partial class AcademiaContext : DbContext
{
    public AcademiaContext(DbContextOptions<AcademiaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aluno> Alunos { get; set; }
    public virtual DbSet<DiasTreino> DiasTreinos { get; set; }
    public virtual DbSet<Exercicio> Exercicios { get; set; }
    public virtual DbSet<FichaExercicio> FichaExercicios { get; set; }
    public virtual DbSet<FichasTreino> FichasTreinos { get; set; }
    public virtual DbSet<Personal> Personais { get; set; }
    public virtual DbSet<PersonalAluno> PersonalAlunos { get; set; }
    public virtual DbSet<Plano> Planos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mantenha aqui todo o conteúdo gerado pelo Scaffold.
        // Não remova as configurações das entidades.

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.HasKey(e => e.AlunoId).HasName("PK__Alunos__C1967D8FAFBF406D");

            entity.Property(e => e.Ativo).HasDefaultValue(true);
            entity.Property(e => e.Cpf).IsFixedLength();
            entity.Property(e => e.DataMatricula).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Plano).WithMany(p => p.Alunos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Alunos__PlanoId__72C60C4A");
        });

        modelBuilder.Entity<DiasTreino>(entity =>
        {
            entity.HasKey(e => e.DiaTreinoId).HasName("PK__DiasTrei__44D8FE770BB511A3");

            entity.HasOne(d => d.Ficha).WithMany(p => p.DiasTreinos)
                .HasConstraintName("FK__DiasTrein__Ficha__04E4BC85");
        });

        modelBuilder.Entity<Exercicio>(entity =>
        {
            entity.HasKey(e => e.ExercicioId).HasName("PK__Exercici__E0E0CD7F088C1C2A");

            entity.Property(e => e.Ativo).HasDefaultValue(true);
        });

        modelBuilder.Entity<FichaExercicio>(entity =>
        {
            entity.HasKey(e => e.FichaExercicioId).HasName("PK__FichaExe__C0E39BDC24ACE7BD");

            entity.HasOne(d => d.DiaTreino).WithMany(p => p.FichaExercicios)
                .HasConstraintName("FK__FichaExer__DiaTr__07C12930");

            entity.HasOne(d => d.Exercicio).WithMany(p => p.FichaExercicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FichaExer__Exerc__08B54D69");
        });

        modelBuilder.Entity<FichasTreino>(entity =>
        {
            entity.HasKey(e => e.FichaId).HasName("PK__FichasTr__0C37E560EC8B25FD");

            entity.Property(e => e.Ativa).HasDefaultValue(true);
            entity.Property(e => e.DataCriacao).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Aluno).WithMany(p => p.FichasTreinos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FichasTre__Aluno__7F2BE32F");

            entity.HasOne(d => d.Personal).WithMany(p => p.FichasTreinos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FichasTre__Perso__00200768");

            entity.HasOne(d => d.PersonalAluno).WithMany(p => p.FichasTreinos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FichasTreino__02084FDA");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personai__283437F38D06553A");

            entity.Property(e => e.Ativo).HasDefaultValue(true);
        });

        modelBuilder.Entity<PersonalAluno>(entity =>
        {
            entity.HasKey(e => new { e.PersonalId, e.AlunoId })
                .HasName("PK__Personal__C42D502B011202E4");

            entity.Property(e => e.Ativo).HasDefaultValue(true);

            entity.HasOne(d => d.Aluno).WithMany(p => p.PersonalAlunos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonalA__Aluno__778AC167");

            entity.HasOne(d => d.Personal).WithMany(p => p.PersonalAlunos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonalA__Perso__76969D2E");
        });

        modelBuilder.Entity<Plano>(entity =>
        {
            entity.HasKey(e => e.PlanoId).HasName("PK__Planos__9F2CD00C5E85604B");

            entity.Property(e => e.Ativo).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
