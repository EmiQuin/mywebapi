using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace mywebapi;

public class ToDoContext : DbContext
{
    public DbSet<ToDoItem> ToDoItems { get; set; }

    public string DbPath { get; }

    public ToDoContext()
    {
        DbPath = "todo.db";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }
}