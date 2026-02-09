using System;
using System.Collections.ObjectModel;

namespace System.Net.Mail
{
	// Token: 0x02000269 RID: 617
	public sealed class LinkedResourceCollection : Collection<LinkedResource>, IDisposable
	{
		// Token: 0x06001720 RID: 5920 RVA: 0x000763A4 File Offset: 0x000745A4
		internal LinkedResourceCollection()
		{
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x000763AC File Offset: 0x000745AC
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			foreach (LinkedResource linkedResource in this)
			{
				linkedResource.Dispose();
			}
			base.Clear();
			this.disposed = true;
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x0007640C File Offset: 0x0007460C
		protected override void RemoveItem(int index)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.RemoveItem(index);
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0007642E File Offset: 0x0007462E
		protected override void ClearItems()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.ClearItems();
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x0007644F File Offset: 0x0007464F
		protected override void SetItem(int index, LinkedResource item)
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

		// Token: 0x06001725 RID: 5925 RVA: 0x00076480 File Offset: 0x00074680
		protected override void InsertItem(int index, LinkedResource item)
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

		// Token: 0x0400178D RID: 6029
		private bool disposed;
	}
}
