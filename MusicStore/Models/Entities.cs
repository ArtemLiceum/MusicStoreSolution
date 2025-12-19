using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MusicStore.Models
{
    public class Musician
    {
        public int MusicianId { get; set; }
        [Required]
        public string FullName { get; set; }
        public string? Nickname { get; set; }

        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }

    public class Group
    {
        public int GroupId { get; set; }
        [Required]
        public string GroupName { get; set; }

        public ICollection<Musician> Musicians { get; set; } = new List<Musician>();
        public ICollection<Composition> Compositions { get; set; } = new List<Composition>();
    }

    public class Style
    {
        public int StyleId { get; set; }
        [Required]
        public string StyleName { get; set; }

        public ICollection<Composition> Compositions { get; set; } = new List<Composition>();
    }

    public class Composition
    {
        public int CompositionId { get; set; }
        [Required]
        public string CompositionName { get; set; }
        public int YearOfRelease { get; set; }
        public TimeSpan? Duration { get; set; }

        public int? StyleId { get; set; }
        public Style? Style { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }

        public ICollection<DiskComposition> DiskCompositions { get; set; } = new List<DiskComposition>();
    }

    public class Disk
    {
        public int DiskId { get; set; }
        [Required]
        public string DiskName { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int CopiesCount { get; set; }
        public decimal Price { get; set; }

        public ICollection<DiskComposition> DiskCompositions { get; set; } = new List<DiskComposition>();
        public ICollection<PurchaseDisk> PurchaseDisks { get; set; } = new List<PurchaseDisk>();
    }

    public class DiskComposition
    {
        public int DiskId { get; set; }
        public Disk Disk { get; set; }

        public int CompositionId { get; set; }
        public Composition Composition { get; set; }
    }

    public class Customer
    {
        public int CustomerId { get; set; }
        [Required]
        public string FullName { get; set; }

        // Link to ASP.NET Identity user
        public string? IdentityUserId { get; set; }

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }

    public class Purchase
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal TotalPrice { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<PurchaseDisk> PurchaseDisks { get; set; } = new List<PurchaseDisk>();
    }

    public class PurchaseDisk
    {
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        public int DiskId { get; set; }
        public Disk Disk { get; set; }

        public int Quantity { get; set; }
    }
}
