using System;
using GreedFoxShared.SharedModels;
using Microsoft.EntityFrameworkCore;

namespace GreedFoxBackground.Data;

public class AppDataContext : DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
    {
        
    }
    public DbSet<Role> Roles {get; set;}
    public DbSet<Datalogs> UserDatalogs {get; set;}
    public DbSet<User> Users {get; set;}
    public DbSet<AdultRate> AdultRates {get; set;}
    public DbSet<StatusUser> StatusesUsers {get; set;}
    public DbSet<StatusRoom> StatusesRoom {get; set;}
    public DbSet<Game> Games {get; set;}
    public DbSet<GameTheme> GameThemes {get; set;}
    public DbSet<GameCategory> GameCategories {get; set;}
    public DbSet<Genre> Genres {get; set;}
    public DbSet<GenresInGame> GenresInGames {get; set;}
    public DbSet<ListGames> ListGames {get; set;}
    public DbSet<Licension> Licensions {get; set;}
    public DbSet<Room> Rooms {get; set;}
    public DbSet<PlayerInRoom> Players {get; set;}
    public DbSet<Order> Orders {get; set;}
    public DbSet<StatusOrder> StatusesOrder {get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Role>().ToTable("role");
        modelBuilder.Entity<Datalogs>().ToTable("datalogs");
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<StatusUser>().ToTable("statuses_user");
        modelBuilder.Entity<AdultRate>().ToTable("adult_rate");
        modelBuilder.Entity<Game>().ToTable("game");
        modelBuilder.Entity<GameCategory>().ToTable("game_category");
        modelBuilder.Entity<GameTheme>().ToTable("game_theme");
        modelBuilder.Entity<Genre>().ToTable("genre");
        modelBuilder.Entity<GenresInGame>().ToTable("genres_in_game");
        modelBuilder.Entity<ListGames>().ToTable("list_games");
        modelBuilder.Entity<Licension>().ToTable("licensions");
        modelBuilder.Entity<Room>().ToTable("room");
        modelBuilder.Entity<StatusRoom>().ToTable("status_room");
        modelBuilder.Entity<PlayerInRoom>().ToTable("players_in_room");
        modelBuilder.Entity<Order>().ToTable("orders");
        modelBuilder.Entity<StatusOrder>().ToTable("status_order");
    }   
}
