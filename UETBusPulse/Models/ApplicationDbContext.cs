using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UETBusPulse.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminAuditLog> AdminAuditLogs { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<BusDriverAssignment> BusDriverAssignments { get; set; }

    public virtual DbSet<BusLocation> BusLocations { get; set; }

    public virtual DbSet<BusRouteAssignment> BusRouteAssignments { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<RouteStop> RouteStops { get; set; }

    public virtual DbSet<Stop> Stops { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripCombination> TripCombinations { get; set; }

    public virtual DbSet<TripCombinationRequest> TripCombinationRequests { get; set; }

    public virtual DbSet<TripStop> TripStops { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminAuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditLogId).HasName("PK__AdminAud__EB5F6CBD58A0A580");

            entity.ToTable("AdminAuditLog");

            entity.HasIndex(e => e.ActionTime, "IX_AdminAuditLog_ActionTime");

            entity.HasIndex(e => e.AdminId, "IX_AdminAuditLog_AdminId");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "IX_AdminAuditLog_Entity");

            entity.Property(e => e.ActionType).HasMaxLength(100);
            entity.Property(e => e.AdminNameSnapshot).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EntityType).HasMaxLength(50);

            entity.HasOne(d => d.Admin).WithMany(p => p.AdminAuditLogs)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_AdminAuditLog_Admin");
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.BusId).HasName("PK__Bus__6A0F60B5B991365D");

            entity.ToTable("Bus");

            entity.HasIndex(e => e.BusNumber, "UQ_Bus_BusNumber").IsUnique();

            entity.HasIndex(e => e.RegistrationNumber, "UQ_Bus_RegistrationNumber").IsUnique();

            entity.Property(e => e.BusNumber).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Bus_IsActive");
            entity.Property(e => e.RegistrationNumber).HasMaxLength(30);
        });

        modelBuilder.Entity<BusDriverAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__BusDrive__32499E777A9AF523");

            entity.ToTable("BusDriverAssignment");

            entity.HasIndex(e => e.BusId, "UX_BusDriverAssignment_CurrentBus")
                .IsUnique()
                .HasFilter("([EndDate] IS NULL AND [BusId] IS NOT NULL)");

            entity.HasIndex(e => e.DriverId, "UX_BusDriverAssignment_CurrentDriver")
                .IsUnique()
                .HasFilter("([EndDate] IS NULL AND [DriverId] IS NOT NULL)");

            entity.Property(e => e.BusNumberSnapshot).HasMaxLength(20);
            entity.Property(e => e.BusRegistrationNumberSnapshot).HasMaxLength(30);
            entity.Property(e => e.DriverNameSnapshot).HasMaxLength(50);

            entity.HasOne(d => d.Bus).WithOne(p => p.BusDriverAssignment)
                .HasForeignKey<BusDriverAssignment>(d => d.BusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BusDriverAssignment_Bus");

            entity.HasOne(d => d.Driver).WithOne(p => p.BusDriverAssignment)
                .HasForeignKey<BusDriverAssignment>(d => d.DriverId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BusDriverAssignment_Driver");
        });

        modelBuilder.Entity<BusLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__BusLocat__E7FEA4978CF42353");

            entity.ToTable("BusLocation");

            entity.HasIndex(e => new { e.TripId, e.RecordedAt }, "IX_BusLocation_Trip_RecordedAt");

            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");

            entity.HasOne(d => d.Trip).WithMany(p => p.BusLocations)
                .HasForeignKey(d => d.TripId)
                .HasConstraintName("FK_BusLocation_Trip");
        });

        modelBuilder.Entity<BusRouteAssignment>(entity =>
        {
            entity.HasKey(e => e.BusRouteAssignmentId).HasName("PK__BusRoute__4EB32A21D86FC175");

            entity.ToTable("BusRouteAssignment");

            entity.HasIndex(e => e.BusId, "UX_BusRouteAssignment_CurrentBus")
                .IsUnique()
                .HasFilter("([EndDate] IS NULL AND [BusId] IS NOT NULL)");

            entity.Property(e => e.BusNumberSnapshot).HasMaxLength(20);
            entity.Property(e => e.BusRegistrationNumberSnapshot).HasMaxLength(30);

            entity.HasOne(d => d.Bus).WithOne(p => p.BusRouteAssignment)
                .HasForeignKey<BusRouteAssignment>(d => d.BusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BusRouteAssignment_Bus");

            entity.HasOne(d => d.Route).WithMany(p => p.BusRouteAssignments)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusRouteAssignment_Route");
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.RouteId).HasName("PK__Route__80979B4DDCF836E3");

            entity.ToTable("Route");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.EndingPoint).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Route_IsActive");
            entity.Property(e => e.RouteName).HasMaxLength(100);
            entity.Property(e => e.StartingPoint).HasMaxLength(150);
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.HasKey(e => e.RouteStopId).HasName("PK__RouteSto__37A9A5FA28C853EC");

            entity.ToTable("RouteStop");

            entity.HasIndex(e => new { e.RouteId, e.StopOrder }, "UQ_RouteStop_Route_Order").IsUnique();

            entity.HasIndex(e => new { e.RouteId, e.StopId }, "UQ_RouteStop_Route_Stop").IsUnique();

            entity.HasOne(d => d.Route).WithMany(p => p.RouteStops)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RouteStop_Route");

            entity.HasOne(d => d.Stop).WithMany(p => p.RouteStops)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RouteStop_Stop");
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.HasKey(e => e.StopId).HasName("PK__Stop__EB6A38F4C3110C60");

            entity.ToTable("Stop");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.StopName).HasMaxLength(100);
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId).HasName("PK__Trip__51DC713E3A6F03C9");

            entity.ToTable("Trip");

            entity.HasIndex(e => e.DriverId, "UX_Trip_ActiveDriver")
                .IsUnique()
                .HasFilter("([TripStatus]='InProgress' AND [DriverId] IS NOT NULL)");

            entity.HasIndex(e => e.RouteId, "UX_Trip_ActiveRoute")
                .IsUnique()
                .HasFilter("([TripStatus]='InProgress')");

            entity.Property(e => e.BusNumberSnapshot).HasMaxLength(20);
            entity.Property(e => e.BusRegistrationNumberSnapshot).HasMaxLength(30);
            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.DriverNameSnapshot).HasMaxLength(50);
            entity.Property(e => e.EndReason).HasMaxLength(30);
            entity.Property(e => e.TripStatus).HasMaxLength(30);

            entity.HasOne(d => d.CancelledByAdmin).WithMany(p => p.TripCancelledByAdmins)
                .HasForeignKey(d => d.CancelledByAdminId)
                .HasConstraintName("FK_Trip_CancelledByAdmin");

            entity.HasOne(d => d.Driver).WithOne(p => p.TripDriver)
                .HasForeignKey<Trip>(d => d.DriverId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Trip_Driver");

            entity.HasOne(d => d.Route).WithOne(p => p.Trip)
                .HasForeignKey<Trip>(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trip_Route");
        });

        modelBuilder.Entity<TripCombination>(entity =>
        {
            entity.HasKey(e => e.CombinationId).HasName("PK__TripComb__D188AC02790D2203");

            entity.ToTable("TripCombination", tb => tb.HasTrigger("TR_TripCombination_PreventDuplicateTrip"));

            entity.HasIndex(e => e.TripId1, "IX_TripCombination_TripId1");

            entity.HasIndex(e => e.TripId2, "IX_TripCombination_TripId2");

            entity.HasIndex(e => new { e.TripId1, e.TripId2 }, "UQ_Combination_Pair").IsUnique();

            entity.Property(e => e.MeetingLatitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.MeetingLongitude).HasColumnType("decimal(10, 7)");

            entity.HasOne(d => d.ContinuingTrip).WithMany(p => p.TripCombinationContinuingTrips)
                .HasForeignKey(d => d.ContinuingTripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Combination_ContinuingTrip");

            entity.HasOne(d => d.TripId1Navigation).WithMany(p => p.TripCombinationTripId1Navigations)
                .HasForeignKey(d => d.TripId1)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Combination_Trip1");

            entity.HasOne(d => d.TripId2Navigation).WithMany(p => p.TripCombinationTripId2Navigations)
                .HasForeignKey(d => d.TripId2)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Combination_Trip2");
        });

        modelBuilder.Entity<TripCombinationRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__TripComb__33A8517AA56967A6");

            entity.ToTable("TripCombinationRequest");

            entity.Property(e => e.MeetingLatitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.MeetingLongitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.RequestStatus).HasMaxLength(40);

            entity.HasOne(d => d.FinalContinuingTrip).WithMany(p => p.TripCombinationRequestFinalContinuingTrips)
                .HasForeignKey(d => d.FinalContinuingTripId)
                .HasConstraintName("FK_Request_FinalTrip");

            entity.HasOne(d => d.ProposedContinuingTrip).WithMany(p => p.TripCombinationRequestProposedContinuingTrips)
                .HasForeignKey(d => d.ProposedContinuingTripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_ProposedTrip");

            entity.HasOne(d => d.ProposerDriver).WithMany(p => p.TripCombinationRequestProposerDrivers)
                .HasForeignKey(d => d.ProposerDriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_Proposer");

            entity.HasOne(d => d.RequestedContinuingTrip).WithMany(p => p.TripCombinationRequestRequestedContinuingTrips)
                .HasForeignKey(d => d.RequestedContinuingTripId)
                .HasConstraintName("FK_Request_RequestedTrip");

            entity.HasOne(d => d.RespondingDriver).WithMany(p => p.TripCombinationRequestRespondingDrivers)
                .HasForeignKey(d => d.RespondingDriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_Responder");

            entity.HasOne(d => d.TripId1Navigation).WithMany(p => p.TripCombinationRequestTripId1Navigations)
                .HasForeignKey(d => d.TripId1)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_Trip1");

            entity.HasOne(d => d.TripId2Navigation).WithMany(p => p.TripCombinationRequestTripId2Navigations)
                .HasForeignKey(d => d.TripId2)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_Trip2");
        });

        modelBuilder.Entity<TripStop>(entity =>
        {
            entity.HasKey(e => e.TripStopId).HasName("PK__TripStop__4476156D991EE40D");

            entity.ToTable("TripStop");

            entity.HasIndex(e => new { e.TripId, e.StopOrder }, "UQ_TripStop_Trip_Order").IsUnique();

            entity.HasIndex(e => new { e.TripId, e.StopId }, "UQ_TripStop_Trip_Stop").IsUnique();

            entity.HasOne(d => d.Stop).WithMany(p => p.TripStops)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TripStop_Stop");

            entity.HasOne(d => d.Trip).WithMany(p => p.TripStops)
                .HasForeignKey(d => d.TripId)
                .HasConstraintName("FK_TripStop_Trip");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C0368E4DE");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ_User_Email").IsUnique();

            entity.HasIndex(e => e.Username, "UQ_User_Username").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_User_IsActive");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
