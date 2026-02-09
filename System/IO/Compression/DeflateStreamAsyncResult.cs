using System;
using System.Threading;

namespace System.IO.Compression
{
	// Token: 0x02000426 RID: 1062
	internal class DeflateStreamAsyncResult : IAsyncResult
	{
		// Token: 0x060027D2 RID: 10194 RVA: 0x000B6FC6 File Offset: 0x000B51C6
		public DeflateStreamAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int count)
		{
			this.buffer = buffer;
			this.offset = offset;
			this.count = count;
			this.m_CompletedSynchronously = true;
			this.m_AsyncObject = asyncObject;
			this.m_AsyncState = asyncState;
			this.m_AsyncCallback = asyncCallback;
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x000B7002 File Offset: 0x000B5202
		public object AsyncState
		{
			get
			{
				return this.m_AsyncState;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x000B700C File Offset: 0x000B520C
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				int completed = this.m_Completed;
				if (this.m_Event == null)
				{
					Interlocked.CompareExchange(ref this.m_Event, new ManualResetEvent(completed != 0), null);
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				if (completed == 0 && this.m_Completed != 0)
				{
					manualResetEvent.Set();
				}
				return manualResetEvent;
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x000B705D File Offset: 0x000B525D
		public bool CompletedSynchronously
		{
			get
			{
				return this.m_CompletedSynchronously;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x000B7065 File Offset: 0x000B5265
		public bool IsCompleted
		{
			get
			{
				return this.m_Completed != 0;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060027D7 RID: 10199 RVA: 0x000B7070 File Offset: 0x000B5270
		internal object Result
		{
			get
			{
				return this.m_Result;
			}
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x000B7078 File Offset: 0x000B5278
		internal void Close()
		{
			if (this.m_Event != null)
			{
				((ManualResetEvent)this.m_Event).Close();
			}
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x000B7092 File Offset: 0x000B5292
		internal void InvokeCallback(bool completedSynchronously, object result)
		{
			this.Complete(completedSynchronously, result);
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x000B709C File Offset: 0x000B529C
		internal void InvokeCallback(object result)
		{
			this.Complete(result);
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x000B70A5 File Offset: 0x000B52A5
		private void Complete(bool completedSynchronously, object result)
		{
			this.m_CompletedSynchronously = completedSynchronously;
			this.Complete(result);
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x000B70B8 File Offset: 0x000B52B8
		private void Complete(object result)
		{
			this.m_Result = result;
			Interlocked.Increment(ref this.m_Completed);
			if (this.m_Event != null)
			{
				((ManualResetEvent)this.m_Event).Set();
			}
			if (Interlocked.Increment(ref this.m_InvokedCallback) == 1 && this.m_AsyncCallback != null)
			{
				this.m_AsyncCallback(this);
			}
		}

		// Token: 0x04002183 RID: 8579
		public byte[] buffer;

		// Token: 0x04002184 RID: 8580
		public int offset;

		// Token: 0x04002185 RID: 8581
		public int count;

		// Token: 0x04002186 RID: 8582
		public bool isWrite;

		// Token: 0x04002187 RID: 8583
		private object m_AsyncObject;

		// Token: 0x04002188 RID: 8584
		private object m_AsyncState;

		// Token: 0x04002189 RID: 8585
		private AsyncCallback m_AsyncCallback;

		// Token: 0x0400218A RID: 8586
		private object m_Result;

		// Token: 0x0400218B RID: 8587
		internal bool m_CompletedSynchronously;

		// Token: 0x0400218C RID: 8588
		private int m_InvokedCallback;

		// Token: 0x0400218D RID: 8589
		private int m_Completed;

		// Token: 0x0400218E RID: 8590
		private object m_Event;
	}
}
