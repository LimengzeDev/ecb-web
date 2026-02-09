using System;
using System.IO;

namespace System.Net.Security
{
	// Token: 0x02000354 RID: 852
	public abstract class AuthenticatedStream : Stream
	{
		// Token: 0x06001E83 RID: 7811 RVA: 0x0008F860 File Offset: 0x0008DA60
		protected AuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen)
		{
			if (innerStream == null || innerStream == Stream.Null)
			{
				throw new ArgumentNullException("innerStream");
			}
			if (!innerStream.CanRead || !innerStream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("net_io_must_be_rw_stream"), "innerStream");
			}
			this._InnerStream = innerStream;
			this._LeaveStreamOpen = leaveInnerStreamOpen;
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x0008F8BC File Offset: 0x0008DABC
		public bool LeaveInnerStreamOpen
		{
			get
			{
				return this._LeaveStreamOpen;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x0008F8C4 File Offset: 0x0008DAC4
		protected Stream InnerStream
		{
			get
			{
				return this._InnerStream;
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0008F8CC File Offset: 0x0008DACC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._LeaveStreamOpen)
					{
						this._InnerStream.Flush();
					}
					else
					{
						this._InnerStream.Close();
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001E87 RID: 7815
		public abstract bool IsAuthenticated { get; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001E88 RID: 7816
		public abstract bool IsMutuallyAuthenticated { get; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001E89 RID: 7817
		public abstract bool IsEncrypted { get; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001E8A RID: 7818
		public abstract bool IsSigned { get; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001E8B RID: 7819
		public abstract bool IsServer { get; }

		// Token: 0x04001CD0 RID: 7376
		private Stream _InnerStream;

		// Token: 0x04001CD1 RID: 7377
		private bool _LeaveStreamOpen;
	}
}
