using System;
using System.Collections.ObjectModel;

namespace System.Net.Mail
{
	// Token: 0x02000258 RID: 600
	public sealed class AttachmentCollection : Collection<Attachment>, IDisposable
	{
		// Token: 0x060016DA RID: 5850 RVA: 0x00075B54 File Offset: 0x00073D54
		internal AttachmentCollection()
		{
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00075B5C File Offset: 0x00073D5C
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			foreach (Attachment attachment in this)
			{
				attachment.Dispose();
			}
			base.Clear();
			this.disposed = true;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00075BBC File Offset: 0x00073DBC
		protected override void RemoveItem(int index)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.RemoveItem(index);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00075BDE File Offset: 0x00073DDE
		protected override void ClearItems()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.ClearItems();
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00075BFF File Offset: 0x00073DFF
		protected override void SetItem(int index, Attachment item)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00075C30 File Offset: 0x00073E30
		protected override void InsertItem(int index, Attachment item)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x04001756 RID: 5974
		private bool disposed;
	}
}
