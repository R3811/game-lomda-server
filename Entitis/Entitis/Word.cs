using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class Word
{
    public int WordId { get; set; }

    public string WordText { get; set; } = null!;

    public string AudioWordUrl { get; set; }

    public virtual ICollection<MailboxWord> MailboxWords { get; set; } = new List<MailboxWord>();
}
