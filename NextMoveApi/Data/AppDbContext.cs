using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NextMoveApi.Entities;

namespace NextMoveApi.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ClickEvent> ClickEvents { get; set; }

    public virtual DbSet<ShortUrl> ShortUrls { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClickEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ClickEve__3214EC07D9C9AE2D");

            entity.HasIndex(e => e.ClickedAt, "IX_ClickEvents_ClickedAt");

            entity.HasIndex(e => e.ShortUrlId, "IX_ClickEvents_ShortUrlId");

            entity.Property(e => e.ClickedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Referrer).HasMaxLength(500);

            entity.HasOne(d => d.ShortUrl).WithMany(p => p.ClickEvents)
                .HasForeignKey(d => d.ShortUrlId)
                .HasConstraintName("FK_ClickEvents_ShortUrls");
        });

        modelBuilder.Entity<ShortUrl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ShortUrl__3214EC0760754E78");

            entity.HasIndex(e => e.ShortCode, "IX_ShortUrls_ShortCode").IsUnique();

            entity.HasIndex(e => e.UserId, "IX_ShortUrls_UserId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastClickedAt).HasColumnType("datetime");
            entity.Property(e => e.OriginalUrl).HasMaxLength(2048);
            entity.Property(e => e.ShortCode).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.ShortUrls)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ShortUrls_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0768369271");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E436CF4566").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105340C10B687").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
