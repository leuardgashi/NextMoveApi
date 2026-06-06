using System;
using System.Collections.Generic;

namespace NextMoveApi.Entities;

public partial class ShortUrl
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string OriginalUrl { get; set; } = null!;

    public string ShortCode { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsActive { get; set; }

    public int TotalClicks { get; set; }

    public DateTime? LastClickedAt { get; set; }

    public virtual ICollection<ClickEvent> ClickEvents { get; set; } = new List<ClickEvent>();

    public virtual User User { get; set; } = null!;
}
