using Microsoft.EntityFrameworkCore;
using SeniorApp.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Area> Areas { get; set; }
    public DbSet<AreaLeader> AreaLeaders { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Operation> Operations { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RoleView> RoleViews { get; set; }
    public DbSet<PreventiveMaintenance> PreventiveMaintenances { get; set; }
    public DbSet<TicketPhoto> TicketPhotos { get; set; }

    // Inventory
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<InventoryEntry> InventoryEntries { get; set; }
    public DbSet<InventoryExit> InventoryExits { get; set; }

    // Overtime
    public DbSet<Overtime> Overtimes { get; set; }
    public DbSet<OvertimeDetail> OvertimeDetails { get; set; }
    public DbSet<OvertimeSignature> OvertimeSignatures { get; set; }
    public DbSet<Schedule> Schedules { get; set; }

    // FATracker
    public DbSet<Project> Projects { get; set; }
    public DbSet<MfgQualityPlanning> MfgQualityPlannings { get; set; }
    public DbSet<Prototype> Prototypes { get; set; }
    public DbSet<FAProductionRun> FAProductionRuns { get; set; }
    public DbSet<SAMFAI> SAMFAIs { get; set; }
    public DbSet<ShipmentPlan> ShipmentPlans { get; set; }
    public DbSet<CustomerFAI> CustomerFAIs { get; set; }
    public DbSet<OEMFAI> OEMFAIs { get; set; }
    public DbSet<LRIP> LRIPs { get; set; }
    public DbSet<FRP> FRPs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==============================
        // FATracker Configuration
        // ==============================

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(e => e.ProjectID);
        });

        modelBuilder.Entity<MfgQualityPlanning>(entity =>
        {
            entity.ToTable("MfgQualityPlanning");
            entity.HasKey(e => e.MfgQualityPlanningID);
            entity.Property(e => e.MfgQualityPlanningID).HasColumnName("MfgID");
            entity.HasOne(m => m.Project)
                .WithMany(p => p.MfgQualityPlannings)
                .HasForeignKey(m => m.ProjectID);
        });

        modelBuilder.Entity<Prototype>(entity =>
        {
            entity.ToTable("Prototype");
            entity.HasKey(e => e.PrototypeID);
            entity.Property(e => e.PrototypeID).HasColumnName("PrototypeID");
            entity.HasOne(p => p.Project)
                .WithMany(pr => pr.Prototypes)
                .HasForeignKey(p => p.ProjectID);
        });

        modelBuilder.Entity<FAProductionRun>(entity =>
        {
            entity.ToTable("FAProductionRun");
            entity.HasKey(e => e.FAProductionRunID);
            entity.Property(e => e.FAProductionRunID).HasColumnName("FAID");
            entity.HasOne(f => f.Project)
                .WithMany(p => p.FAProductionRuns)
                .HasForeignKey(f => f.ProjectID);
        });

        modelBuilder.Entity<SAMFAI>(entity =>
        {
            entity.ToTable("SAMFAI");
            entity.HasKey(e => e.SAMFAIID);
            entity.Property(e => e.SAMFAIID).HasColumnName("SAMID");
            entity.HasOne(s => s.Project)
                .WithMany(p => p.SAMFAIs)
                .HasForeignKey(s => s.ProjectID);
        });

        modelBuilder.Entity<ShipmentPlan>(entity =>
        {
            entity.ToTable("ShipmentPlan");
            entity.HasKey(e => e.ShipmentID);
            entity.Property(e => e.ShipmentID).HasColumnName("ShipmentID");
            entity.HasOne(s => s.Project)
                .WithMany(p => p.ShipmentPlans)
                .HasForeignKey(s => s.ProjectID);
        });

        modelBuilder.Entity<CustomerFAI>(entity =>
        {
            entity.ToTable("CustomerFAI");
            entity.HasKey(e => e.CustomerFAIID);
            entity.Property(e => e.CustomerFAIID).HasColumnName("CustomerFAIID");
            entity.HasOne(c => c.Project)
                .WithMany(p => p.CustomerFAIs)
                .HasForeignKey(c => c.ProjectID);
        });

        modelBuilder.Entity<OEMFAI>(entity =>
        {
            entity.ToTable("OEMFAI");
            entity.HasKey(e => e.OEMFAIID);
            entity.Property(e => e.OEMFAIID).HasColumnName("OEMFAIID");
            entity.HasOne(o => o.Project)
                .WithMany(p => p.OEMFAIs)
                .HasForeignKey(o => o.ProjectID);
        });

        modelBuilder.Entity<LRIP>(entity =>
        {
            entity.ToTable("LRIP");
            entity.HasKey(e => e.LRIPID);
            entity.Property(e => e.LRIPID).HasColumnName("LRIPID");
            entity.HasOne(l => l.Project)
                .WithMany(p => p.LRIPs)
                .HasForeignKey(l => l.ProjectID);
        });

        modelBuilder.Entity<FRP>(entity =>
        {
            entity.ToTable("FRP");
            entity.HasKey(e => e.FRPID);
            entity.Property(e => e.FRPID).HasColumnName("FRPID");
            entity.HasOne(f => f.Project)
                .WithMany(p => p.FRPs)
                .HasForeignKey(f => f.ProjectID);
        });

        // ==============================
        // Ticket Configuration
        // ==============================
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Operator)
            .WithMany(u => u.TicketsAsOperator)
            .HasForeignKey(t => t.OperatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Technician)
            .WithMany(u => u.TicketsAsTechnician)
            .HasForeignKey(t => t.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.PreventiveMaintenance)
            .WithOne(pm => pm.Ticket)
            .HasForeignKey<PreventiveMaintenance>(pm => pm.Ticket_ID);

        // ==============================
        // Inventory Configuration
        // ==============================
        
        modelBuilder.Entity<Inventory>().HasKey(i => i.Id);
        modelBuilder.Entity<InventoryEntry>().HasKey(e => e.Id);
        modelBuilder.Entity<InventoryExit>().HasKey(e => e.Id);

        modelBuilder.Entity<InventoryEntry>()
            .HasOne<Inventory>()
            .WithMany()
            .HasForeignKey(e => e.Code)
            .HasPrincipalKey(i => i.Code)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryExit>()
            .HasOne<Inventory>()
            .WithMany()
            .HasForeignKey(e => e.Code)
            .HasPrincipalKey(i => i.Code)
            .OnDelete(DeleteBehavior.Restrict);

        // ==============================
        // Overtime Configuration
        // ==============================
        modelBuilder.Entity<OvertimeDetail>()
            .HasOne(d => d.Overtime)
            .WithMany(o => o.Details)
            .HasForeignKey(d => d.Overtime_ID);

        modelBuilder.Entity<OvertimeDetail>()
            .HasOne(d => d.Employee)
            .WithMany(u => u.OvertimeDetails)
            .HasForeignKey(d => d.Employee_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OvertimeSignature>()
            .HasOne(s => s.Overtime)
            .WithMany(o => o.Signatures)
            .HasForeignKey(s => s.Overtime_ID);

        modelBuilder.Entity<OvertimeSignature>()
            .HasOne(s => s.User)
            .WithMany(u => u.OvertimeSignatures)
            .HasForeignKey(s => s.User_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Overtime>()
            .HasOne(o => o.Supervisor)
            .WithMany(u => u.SupervisedOvertimes)
            .HasForeignKey(o => o.Supervisor_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Overtime>()
            .HasOne(o => o.Area)
            .WithMany()
            .HasForeignKey(o => o.Area_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Overtime>()
            .HasOne(o => o.Schedule)
            .WithMany(s => s.Overtimes)
            .HasForeignKey(o => o.Schedule_ID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
