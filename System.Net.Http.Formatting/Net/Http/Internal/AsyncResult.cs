using System;
using System.Net.Http.Properties;
using System.Threading;
using System.Web.Http;

namespace System.Net.Http.Internal
{
	// Token: 0x0200001E RID: 30
	internal abstract class AsyncResult : IAsyncResult
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00004E78 File Offset: 0x00003078
		protected AsyncResult(AsyncCallback callback, object state)
		{
			this._callback = callback;
			this._state = state;
			this._manualResetEvent = new Lazy<ManualResetEvent>(() => new ManualResetEvent(this._isCompleted));
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004EB7 File Offset: 0x000030B7
		public object AsyncState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004EC0 File Offset: 0x000030C0
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				if (this._endCalled)
				{
					throw Error.InvalidOperation(Resources.AsyncResult_CannotGetHandleAfterEnd, new object[]
					{
						base.GetType().Name
					});
				}
				return this._manualResetEvent.Value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004F01 File Offset: 0x00003101
		public bool CompletedSynchronously
		{
			get
			{
				return this._completedSynchronously;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004F09 File Offset: 0x00003109
		public bool HasCallback
		{
			get
			{
				return this._callback != null;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004F17 File Offset: 0x00003117
		public bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004F20 File Offset: 0x00003120
		protected void Complete(bool completedSynchronously)
		{
			if (this._isCompleted)
			{
				throw Error.InvalidOperation(Resources.AsyncResult_MultipleCompletes, new object[]
				{
					base.GetType().Name
				});
			}
			this._completedSynchronously = completedSynchronously;
			this._isCompleted = true;
			if (this._manualResetEvent.IsValueCreated)
			{
				this._manualResetEvent.Value.Set();
			}
			if (this._callback != null)
			{
				try
				{
					this._callback(this);
				}
				catch (Exception innerException)
				{
					throw Error.InvalidOperation(innerException, Resources.AsyncResult_CallbackThrewException, new object[0]);
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004FBC File Offset: 0x000031BC
		protected void Complete(bool completedSynchronously, Exception exception)
		{
			this._exception = exception;
			this.Complete(completedSynchronously);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004FCC File Offset: 0x000031CC
		protected static TAsyncResult End<TAsyncResult>(IAsyncResult result) where TAsyncResult : AsyncResult
		{
			if (result == null)
			{
				throw Error.ArgumentNull("result");
			}
			TAsyncResult tasyncResult = result as TAsyncResult;
			if (tasyncResult == null)
			{
				throw Error.Argument("result", Resources.AsyncResult_ResultMismatch, new object[0]);
			}
			if (!tasyncResult._isCompleted)
			{
				tasyncResult.AsyncWaitHandle.WaitOne();
			}
			if (tasyncResult._endCalled)
			{
				throw Error.InvalidOperation(Resources.AsyncResult_MultipleEnds, new object[0]);
			}
			tasyncResult._endCalled = true;
			if (tasyncResult._manualResetEvent.IsValueCreated)
			{
				tasyncResult._manualResetEvent.Value.Close();
			}
			if (tasyncResult._exception != null)
			{
				throw tasyncResult._exception;
			}
			return tasyncResult;
		}

		// Token: 0x0400002E RID: 46
		private AsyncCallback _callback;

		// Token: 0x0400002F RID: 47
		private object _state;

		// Token: 0x04000030 RID: 48
		private bool _isCompleted;

		// Token: 0x04000031 RID: 49
		private bool _completedSynchronously;

		// Token: 0x04000032 RID: 50
		private bool _endCalled;

		// Token: 0x04000033 RID: 51
		private Exception _exception;

		// Token: 0x04000034 RID: 52
		private Lazy<ManualResetEvent> _manualResetEvent;
	}
}
