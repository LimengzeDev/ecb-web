using System;
using System.DirectoryServices;

namespace System.Web.DataAccess
{
	// Token: 0x020001A9 RID: 425
	internal sealed class DirectoryEntryHolder
	{
		// Token: 0x06001647 RID: 5703 RVA: 0x000466BA File Offset: 0x000448BA
		internal DirectoryEntryHolder(DirectoryEntry entry)
		{
			this.entry = entry;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000466C9 File Offset: 0x000448C9
		internal void Open(HttpContext context, bool revertImpersonate)
		{
			if (this.opened)
			{
				return;
			}
			if (revertImpersonate)
			{
				this.ctx = new ApplicationImpersonationContext();
			}
			else
			{
				this.ctx = null;
			}
			this.opened = true;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000466F2 File Offset: 0x000448F2
		internal void Close()
		{
			if (!this.opened)
			{
				return;
			}
			this.entry.Dispose();
			this.RestoreImpersonation();
			this.opened = false;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00046715 File Offset: 0x00044915
		internal void RestoreImpersonation()
		{
			if (this.ctx != null)
			{
				this.ctx.Undo();
				this.ctx = null;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x00046731 File Offset: 0x00044931
		internal DirectoryEntry DirectoryEntry
		{
			get
			{
				return this.entry;
			}
		}

		// Token: 0x0400168C RID: 5772
		private ImpersonationContext ctx;

		// Token: 0x0400168D RID: 5773
		private bool opened;

		// Token: 0x0400168E RID: 5774
		private DirectoryEntry entry;
	}
}
