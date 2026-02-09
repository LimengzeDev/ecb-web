using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000613 RID: 1555
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class SerializationStore : IDisposable
	{
		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060038E3 RID: 14563
		public abstract ICollection Errors { get; }

		// Token: 0x060038E4 RID: 14564
		public abstract void Close();

		// Token: 0x060038E5 RID: 14565
		public abstract void Save(Stream stream);

		// Token: 0x060038E6 RID: 14566 RVA: 0x000F174B File Offset: 0x000EF94B
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000F1754 File Offset: 0x000EF954
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}
	}
}
