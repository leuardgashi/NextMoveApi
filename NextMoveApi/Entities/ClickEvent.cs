using System;
using System.Collections.Generic;

namespace NextMoveApi.Entities;

public partial class ClickEvent
{
    public long Id { get; set; }

    public int ShortUrlId { get; set; }

    public DateTime ClickedAt { get; set; }

    public string? Referrer { get; set; }

    public string? UserAgent { get; set; }

    public virtual ShortUrl ShortUrl { get; set; } = null!;
}
