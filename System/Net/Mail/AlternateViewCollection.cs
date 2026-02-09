using System;
using System.Collections.ObjectModel;

namespace System.Net.Mail
{
	// Token: 0x02000255 RID: 597
	public sealed class AlternateViewCollection : Collection<AlternateView>, IDisposable
	{
		// Token: 0x060016A9 RID: 5801 RVA: 0x00075194 File Offset: 0x00073394
		internal AlternateViewCollection()
		{
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0007519C File Offset: 0x0007339C
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			foreach (AlternateView alternateView in this)
			{
				alternateView.Dispose();
			}
			base.Clear();
			this.disposed = true;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000751FC File Offset: 0x000733FC
		protected override void RemoveItem(int index)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.RemoveItem(index);
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0007521E File Offset: 0x0007341E
		protected override void ClearItems()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.ClearItems();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0007523F File Offset: 0x0007343F
		protected override void SetItem(int index, AlternateView item)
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

		// Token: 0x060016AE RID: 5806 RVA: 0x00075270 File Offset: 0x00073470
		protected override void InsertItem(int index, AlternateView item)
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

		// Token: 0x04001751 RID: 5969
		private bool disposed;
	}
}
