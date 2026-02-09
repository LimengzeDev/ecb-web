using System;
using System.IO;

namespace System.Net
{
	// Token: 0x020001A7 RID: 423
	internal sealed class SyncMemoryStream : MemoryStream, IRequestLifetimeTracker
	{
		// Token: 0x0600109B RID: 4251 RVA: 0x0005975C File Offset: 0x0005795C
		internal SyncMemoryStream(byte[] bytes) : base(bytes, false)
		{
			this.m_ReadTimeout = (this.m_WriteTimeout = -1);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00059784 File Offset: 0x00057984
		internal SyncMemoryStream(int initialCapacity) : base(initialCapacity)
		{
			this.m_ReadTimeout = (this.m_WriteTimeout = -1);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x000597A8 File Offset: 0x000579A8
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			int num = this.Read(buffer, offset, count);
			return new LazyAsyncResult(null, state, callback, num);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x000597D0 File Offset: 0x000579D0
		public override int EndRead(IAsyncResult asyncResult)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)asyncResult;
			return (int)lazyAsyncResult.InternalWaitForCompletion();
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x000597EF File Offset: 0x000579EF
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.Write(buffer, offset, count);
			return new LazyAsyncResult(null, state, callback, null);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00059808 File Offset: 0x00057A08
		public override void EndWrite(IAsyncResult asyncResult)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)asyncResult;
			lazyAsyncResult.InternalWaitForCompletion();
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00059823 File Offset: 0x00057A23
		public override bool CanTimeout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00059826 File Offset: 0x00057A26
		// (set) Token: 0x060010A3 RID: 4259 RVA: 0x0005982E File Offset: 0x00057A2E
		public override int ReadTimeout
		{
			get
			{
				return this.m_ReadTimeout;
			}
			set
			{
				this.m_ReadTimeout = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x00059837 File Offset: 0x00057A37
		// (set) Token: 0x060010A5 RID: 4261 RVA: 0x0005983F File Offset: 0x00057A3F
		public override int WriteTimeout
		{
			get
			{
				return this.m_WriteTimeout;
			}
			set
			{
				this.m_WriteTimeout = value;
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00059848 File Offset: 0x00057A48
		public void TrackRequestLifetime(long requestStartTimestamp)
		{
			this.m_RequestLifetimeSetter = new RequestLifetimeSetter(requestStartTimestamp);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00059856 File Offset: 0x00057A56
		protected override void Dispose(bool disposing)
		{
			if (this.m_Disposed)
			{
				return;
			}
			this.m_Disposed = true;
			if (disposing)
			{
				RequestLifetimeSetter.Report(this.m_RequestLifetimeSetter);
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400138A RID: 5002
		private int m_ReadTimeout;

		// Token: 0x0400138B RID: 5003
		private int m_WriteTimeout;

		// Token: 0x0400138C RID: 5004
		private RequestLifetimeSetter m_RequestLifetimeSetter;

		// Token: 0x0400138D RID: 5005
		private bool m_Disposed;
	}
}
