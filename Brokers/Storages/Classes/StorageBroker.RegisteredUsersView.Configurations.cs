// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddRegisteredUsersViewConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<RegisteredUserView>()
                .ToView("RegisteredUsers")
                .HasNoKey();
        }
    }
}
