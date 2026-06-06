using System;
using System.Collections.Generic;

namespace NextMoveApi.Entities;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ShortUrl> ShortUrls { get; set; } = new List<ShortUrl>();
}
