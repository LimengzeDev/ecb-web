using System;
using System.Diagnostics;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001BC RID: 444
	internal class LazyAsyncResult : IAsyncResult
	{
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0005E2A0 File Offset: 0x0005C4A0
		private static LazyAsyncResult.ThreadContext CurrentThreadContext
		{
			get
			{
				LazyAsyncResult.ThreadContext threadContext = LazyAsyncResult.t_ThreadContext;
				if (threadContext == null)
				{
					threadContext = new LazyAsyncResult.ThreadContext();
					LazyAsyncResult.t_ThreadContext = threadContext;
				}
				return threadContext;
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0005E2C3 File Offset: 0x0005C4C3
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = DBNull.Value;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0005E2EB File Offset: 0x0005C4EB
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack, object result)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = result;
			this.m_IntCompleted = 1;
			if (this.m_AsyncCallback != null)
			{
				this.m_AsyncCallback(this);
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0005E32B File Offset: 0x0005C52B
		internal object AsyncObject
		{
			get
			{
				return this.m_AsyncObject;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0005E333 File Offset: 0x0005C533
		public object AsyncState
		{
			get
			{
				return this.m_AsyncState;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0005E33B File Offset: 0x0005C53B
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0005E343 File Offset: 0x0005C543
		protected AsyncCallback AsyncCallback
		{
			get
			{
				return this.m_AsyncCallback;
			}
			set
			{
				this.m_AsyncCallback = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0005E34C File Offset: 0x0005C54C
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				this.m_UserEvent = true;
				if (this.m_IntCompleted == 0)
				{
					Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				while (manualResetEvent == null)
				{
					this.LazilyCreateEvent(out manualResetEvent);
				}
				return manualResetEvent;
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0005E398 File Offset: 0x0005C598
		private bool LazilyCreateEvent(out ManualResetEvent waitHandle)
		{
			waitHandle = new ManualResetEvent(false);
			bool result;
			try
			{
				if (Interlocked.CompareExchange(ref this.m_Event, waitHandle, null) == null)
				{
					if (this.InternalPeekCompleted)
					{
						waitHandle.Set();
					}
					result = true;
				}
				else
				{
					waitHandle.Close();
					waitHandle = (ManualResetEvent)this.m_Event;
					result = false;
				}
			}
			catch
			{
				this.m_Event = null;
				if (waitHandle != null)
				{
					waitHandle.Close();
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0005E410 File Offset: 0x0005C610
		[Conditional("DEBUG")]
		protected void DebugProtectState(bool protect)
		{
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x0005E414 File Offset: 0x0005C614
		public bool CompletedSynchronously
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return num > 0;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0005E444 File Offset: 0x0005C644
		public bool IsCompleted
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return (num & int.MaxValue) != 0;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0005E477 File Offset: 0x0005C677
		internal bool InternalPeekCompleted
		{
			get
			{
				return (this.m_IntCompleted & int.MaxValue) != 0;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0005E488 File Offset: 0x0005C688
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0005E49F File Offset: 0x0005C69F
		internal object Result
		{
			get
			{
				if (this.m_Result != DBNull.Value)
				{
					return this.m_Result;
				}
				return null;
			}
			set
			{
				this.m_Result = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0005E4A8 File Offset: 0x0005C6A8
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0005E4B0 File Offset: 0x0005C6B0
		internal bool EndCalled
		{
			get
			{
				return this.m_EndCalled;
			}
			set
			{
				this.m_EndCalled = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0005E4B9 File Offset: 0x0005C6B9
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0005E4C1 File Offset: 0x0005C6C1
		internal int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0005E4CC File Offset: 0x0005C6CC
		protected void ProtectedInvokeCallback(object result, IntPtr userToken)
		{
			if (result == DBNull.Value)
			{
				throw new ArgumentNullException("result");
			}
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				if (this.m_Result == DBNull.Value)
				{
					this.m_Result = result;
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent != null)
				{
					try
					{
						manualResetEvent.Set();
					}
					catch (ObjectDisposedException)
					{
					}
				}
				this.Complete(userToken);
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0005E554 File Offset: 0x0005C754
		internal void InvokeCallback(object result)
		{
			this.ProtectedInvokeCallback(result, IntPtr.Zero);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0005E562 File Offset: 0x0005C762
		internal void InvokeCallback()
		{
			this.ProtectedInvokeCallback(null, IntPtr.Zero);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0005E570 File Offset: 0x0005C770
		protected virtual void Complete(IntPtr userToken)
		{
			bool flag = false;
			LazyAsyncResult.ThreadContext currentThreadContext = LazyAsyncResult.CurrentThreadContext;
			try
			{
				currentThreadContext.m_NestedIOCount++;
				if (this.m_AsyncCallback != null)
				{
					if (currentThreadContext.m_NestedIOCount >= 50)
					{
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.WorkerThreadComplete));
						flag = true;
					}
					else
					{
						this.m_AsyncCallback(this);
					}
				}
			}
			finally
			{
				currentThreadContext.m_NestedIOCount--;
				if (!flag)
				{
					this.Cleanup();
				}
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0005E5F4 File Offset: 0x0005C7F4
		private void WorkerThreadComplete(object state)
		{
			try
			{
				this.m_AsyncCallback(this);
			}
			finally
			{
				this.Cleanup();
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0005E628 File Offset: 0x0005C828
		protected virtual void Cleanup()
		{
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0005E62A File Offset: 0x0005C82A
		internal object InternalWaitForCompletion()
		{
			return this.WaitForCompletion(true);
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0005E634 File Offset: 0x0005C834
		private object WaitForCompletion(bool snap)
		{
			ManualResetEvent manualResetEvent = null;
			bool flag = false;
			if (!(snap ? this.IsCompleted : this.InternalPeekCompleted))
			{
				manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent == null)
				{
					flag = this.LazilyCreateEvent(out manualResetEvent);
				}
			}
			if (manualResetEvent == null)
			{
				goto IL_75;
			}
			try
			{
				manualResetEvent.WaitOne(-1, false);
				goto IL_75;
			}
			catch (ObjectDisposedException)
			{
				goto IL_75;
			}
			finally
			{
				if (flag && !this.m_UserEvent)
				{
					ManualResetEvent manualResetEvent2 = (ManualResetEvent)this.m_Event;
					this.m_Event = null;
					if (!this.m_UserEvent)
					{
						manualResetEvent2.Close();
					}
				}
			}
			IL_6F:
			Thread.SpinWait(1);
			IL_75:
			if (this.m_Result != DBNull.Value)
			{
				return this.m_Result;
			}
			goto IL_6F;
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0005E6E8 File Offset: 0x0005C8E8
		internal void InternalCleanup()
		{
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				this.m_Result = null;
				this.Cleanup();
			}
		}

		// Token: 0x04001432 RID: 5170
		private const int c_HighBit = -2147483648;

		// Token: 0x04001433 RID: 5171
		private const int c_ForceAsyncCount = 50;

		// Token: 0x04001434 RID: 5172
		[ThreadStatic]
		private static LazyAsyncResult.ThreadContext t_ThreadContext;

		// Token: 0x04001435 RID: 5173
		private object m_AsyncObject;

		// Token: 0x04001436 RID: 5174
		private object m_AsyncState;

		// Token: 0x04001437 RID: 5175
		private AsyncCallback m_AsyncCallback;

		// Token: 0x04001438 RID: 5176
		private object m_Result;

		// Token: 0x04001439 RID: 5177
		private int m_ErrorCode;

		// Token: 0x0400143A RID: 5178
		private int m_IntCompleted;

		// Token: 0x0400143B RID: 5179
		private bool m_EndCalled;

		// Token: 0x0400143C RID: 5180
		private bool m_UserEvent;

		// Token: 0x0400143D RID: 5181
		private object m_Event;

		// Token: 0x0200074E RID: 1870
		private class ThreadContext
		{
			// Token: 0x040031DC RID: 12764
			internal int m_NestedIOCount;
		}
	}
}
