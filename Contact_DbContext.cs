using Microsoft.EntityFrameworkCore;
using My_contact;
using System.Collections.Generic;

public class Contact_DbContext : DbContext
{
    public Contact_DbContext(DbContextOptions<Contact_DbContext> options)
        : base(options) { }

    public DbSet<Contact> Contacts { get; set; }
}