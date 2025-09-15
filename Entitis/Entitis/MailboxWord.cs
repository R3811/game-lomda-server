using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class MailboxWord
{
    public int MailboxWordId { get; set; }

    public int MailboxId { get; set; }

    public int WordId { get; set; }

    public virtual Mailbox Mailbox { get; set; } = null!;

    public virtual Word Word { get; set; } = null!;
}
