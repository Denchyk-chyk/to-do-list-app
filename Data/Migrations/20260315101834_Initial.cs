using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);

        migrationBuilder.CreateTable(
            name: "Tags",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Color = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tags", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TaskStatuses",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaskStatuses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TodoLists",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoLists", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                DueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                StatusId = table.Column<int>(type: "INTEGER", nullable: false),
                AssigneeId = table.Column<string>(type: "TEXT", nullable: true),
                TodoListId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tasks_TaskStatuses_StatusId",
                    column: x => x.StatusId,
                    principalTable: "TaskStatuses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Tasks_TodoLists_TodoListId",
                    column: x => x.TodoListId,
                    principalTable: "TodoLists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TodoListAccesses",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                TodoListId = table.Column<int>(type: "INTEGER", nullable: false),
                AccessLevel = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoListAccesses", x => x.Id);
                table.ForeignKey(
                    name: "FK_TodoListAccesses_TodoLists_TodoListId",
                    column: x => x.TodoListId,
                    principalTable: "TodoLists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TodoListAccesses_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Comments",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Text = table.Column<string>(type: "TEXT", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                AuthorId = table.Column<string>(type: "TEXT", nullable: false),
                TaskId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Comments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Comments_Tasks_TaskId",
                    column: x => x.TaskId,
                    principalTable: "Tasks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TagEntityTaskEntity",
            columns: table => new
            {
                TagsId = table.Column<int>(type: "INTEGER", nullable: false),
                TasksId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TagEntityTaskEntity", x => new { x.TagsId, x.TasksId });
                table.ForeignKey(
                    name: "FK_TagEntityTaskEntity_Tags_TagsId",
                    column: x => x.TagsId,
                    principalTable: "Tags",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TagEntityTaskEntity_Tasks_TasksId",
                    column: x => x.TasksId,
                    principalTable: "Tasks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Comments_TaskId",
            table: "Comments",
            column: "TaskId");

        migrationBuilder.CreateIndex(
            name: "IX_TagEntityTaskEntity_TasksId",
            table: "TagEntityTaskEntity",
            column: "TasksId");

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_StatusId",
            table: "Tasks",
            column: "StatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_TodoListId",
            table: "Tasks",
            column: "TodoListId");

        migrationBuilder.CreateIndex(
            name: "IX_TodoListAccesses_TodoListId",
            table: "TodoListAccesses",
            column: "TodoListId");

        migrationBuilder.CreateIndex(
            name: "IX_TodoListAccesses_UserId",
            table: "TodoListAccesses",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);

        migrationBuilder.DropTable(
            name: "Comments");

        migrationBuilder.DropTable(
            name: "TagEntityTaskEntity");

        migrationBuilder.DropTable(
            name: "TodoListAccesses");

        migrationBuilder.DropTable(
            name: "Tags");

        migrationBuilder.DropTable(
            name: "Tasks");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "TaskStatuses");

        migrationBuilder.DropTable(
            name: "TodoLists");
    }
}
