using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Contexts;

/// <summary>
/// The database context for managing to-do lists and related entities.
/// </summary>
public class TodoListDbContext(DbContextOptions<TodoListDbContext> options) : DbContext(options)
{
    /// <summary>/// Gets or sets the to-do lists./// </summary>
    public DbSet<TodoListEntity> TodoLists { get; set; }

    /// <summary>/// Gets or sets the tasks./// </summary>
    public DbSet<TaskEntity> Tasks { get; set; }

    /// <summary>/// Gets or sets the task statuses./// </summary>
    public DbSet<TaskStatusEntity> TaskStatuses { get; set; }

    /// <summary>/// Gets or sets the tags./// </summary>
    public DbSet<TagEntity> Tags { get; set; }

    /// <summary>/// Gets or sets the comments./// </summary>
    public DbSet<CommentEntity> Comments { get; set; }

    /// <summary>/// Gets or sets the users as they appear in the to-do system./// </summary>
    public DbSet<UserEntity> Users { get; set; }

    /// <summary>/// Gets or sets the access permissions for to-do lists./// </summary>
    public DbSet<TodoListAccessEntity> TodoListAccesses { get; set; }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        base.OnModelCreating(modelBuilder);

        // Many-to-Many: TaskEntity <-> TagEntity
        modelBuilder.Entity<TaskEntity>()
            .HasMany(t => t.Tags)
            .WithMany(t => t.Tasks);

        // Cascade delete for TodoListAccess when TodoList is removed
        modelBuilder.Entity<TodoListAccessEntity>()
            .HasOne(a => a.TodoList)
            .WithMany(l => l.Accesses)
            .HasForeignKey(a => a.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
