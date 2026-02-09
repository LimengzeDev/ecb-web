using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000222 RID: 546
	internal class AsyncProtocolRequest
	{
		// Token: 0x06001406 RID: 5126 RVA: 0x0006A482 File Offset: 0x00068682
		public AsyncProtocolRequest(LazyAsyncResult userAsyncResult)
		{
			this.UserAsyncResult = userAsyncResult;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0006A491 File Offset: 0x00068691
		public void SetNextRequest(byte[] buffer, int offset, int count, AsyncProtocolCallback callback)
		{
			if (this._CompletionStatus != 0)
			{
				throw new InternalException();
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Count = count;
			this._Callback = callback;
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0006A4BE File Offset: 0x000686BE
		internal object AsyncObject
		{
			get
			{
				return this.UserAsyncResult.AsyncObject;
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0006A4CC File Offset: 0x000686CC
		internal void CompleteRequest(int result)
		{
			this.Result = result;
			int num = Interlocked.Exchange(ref this._CompletionStatus, 1);
			if (num == 1)
			{
				throw new InternalException();
			}
			if (num == 2)
			{
				this._CompletionStatus = 0;
				this._Callback(this);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0006A510 File Offset: 0x00068710
		public bool MustCompleteSynchronously
		{
			get
			{
				int num = Interlocked.Exchange(ref this._CompletionStatus, 2);
				if (num == 2)
				{
					throw new InternalException();
				}
				if (num == 1)
				{
					this._CompletionStatus = 0;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0006A542 File Offset: 0x00068742
		internal void CompleteWithError(Exception e)
		{
			this.UserAsyncResult.InvokeCallback(e);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0006A550 File Offset: 0x00068750
		internal void CompleteUser()
		{
			this.UserAsyncResult.InvokeCallback();
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0006A55D File Offset: 0x0006875D
		internal void CompleteUser(object userResult)
		{
			this.UserAsyncResult.InvokeCallback(userResult);
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0006A56B File Offset: 0x0006876B
		internal bool IsUserCompleted
		{
			get
			{
				return this.UserAsyncResult.InternalPeekCompleted;
			}
		}

		// Token: 0x040015F5 RID: 5621
		private AsyncProtocolCallback _Callback;

		// Token: 0x040015F6 RID: 5622
		private int _CompletionStatus;

		// Token: 0x040015F7 RID: 5623
		private const int StatusNotStarted = 0;

		// Token: 0x040015F8 RID: 5624
		private const int StatusCompleted = 1;

		// Token: 0x040015F9 RID: 5625
		private const int StatusCheckedOnSyncCompletion = 2;

		// Token: 0x040015FA RID: 5626
		public LazyAsyncResult UserAsyncResult;

		// Token: 0x040015FB RID: 5627
		public int Result;

		// Token: 0x040015FC RID: 5628
		public object AsyncState;

		// Token: 0x040015FD RID: 5629
		public byte[] Buffer;

		// Token: 0x040015FE RID: 5630
		public int Offset;

		// Token: 0x040015FF RID: 5631
		public int Count;
	}
}
