using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class Mailbox
{
    public int MailboxId { get; set; }

    public virtual ICollection<MailboxWord> MailboxWords { get; set; } = new List<MailboxWord>();
}
