using System;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001CE RID: 462
	internal struct WithinCancellableCallbackTaskAwaitable
	{
		// Token: 0x06001771 RID: 6001 RVA: 0x0004987B File Offset: 0x00047A7B
		public WithinCancellableCallbackTaskAwaitable(HttpContext context, TaskAwaiter innerAwaiter)
		{
			this._awaiter = new WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter(context, innerAwaiter);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0004988A File Offset: 0x00047A8A
		public WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter GetAwaiter()
		{
			return this._awaiter;
		}

		// Token: 0x04001710 RID: 5904
		internal static readonly WithinCancellableCallbackTaskAwaitable Completed = new WithinCancellableCallbackTaskAwaitable(null, Task.FromResult<object>(null).GetAwaiter());

		// Token: 0x04001711 RID: 5905
		private readonly WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter _awaiter;

		// Token: 0x02000938 RID: 2360
		internal struct WithinCancellableCallbackTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x0600695D RID: 26973 RVA: 0x00176FA7 File Offset: 0x001751A7
			internal WithinCancellableCallbackTaskAwaiter(HttpContext context, TaskAwaiter innerAwaiter)
			{
				this._context = context;
				this._innerAwaiter = innerAwaiter;
			}

			// Token: 0x17001D1F RID: 7455
			// (get) Token: 0x0600695E RID: 26974 RVA: 0x00176FB8 File Offset: 0x001751B8
			public bool IsCompleted
			{
				get
				{
					return this._innerAwaiter.IsCompleted;
				}
			}

			// Token: 0x0600695F RID: 26975 RVA: 0x00176FD4 File Offset: 0x001751D4
			public void GetResult()
			{
				this._innerAwaiter.GetResult();
				HttpContext context = this._context;
				if (context != null)
				{
					context.Response.ObserveResponseEndCalled();
				}
			}

			// Token: 0x06006960 RID: 26976 RVA: 0x00177004 File Offset: 0x00175204
			public void OnCompleted(Action continuation)
			{
				Action continuation2 = this.WrapContinuation(continuation);
				this._innerAwaiter.OnCompleted(continuation2);
			}

			// Token: 0x06006961 RID: 26977 RVA: 0x00177028 File Offset: 0x00175228
			[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
			public void UnsafeOnCompleted(Action continuation)
			{
				Action continuation2 = this.WrapContinuation(continuation);
				this._innerAwaiter.UnsafeOnCompleted(continuation2);
			}

			// Token: 0x06006962 RID: 26978 RVA: 0x0017704C File Offset: 0x0017524C
			private Action WrapContinuation(Action continuation)
			{
				HttpContext context = this._context;
				if (context == null)
				{
					return continuation;
				}
				return delegate()
				{
					context.InvokeCancellableCallback(WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter._shunt, continuation);
				};
			}

			// Token: 0x04003796 RID: 14230
			private static readonly WaitCallback _shunt = delegate(object state)
			{
				((Action)state)();
			};

			// Token: 0x04003797 RID: 14231
			private readonly HttpContext _context;

			// Token: 0x04003798 RID: 14232
			private readonly TaskAwaiter _innerAwaiter;
		}
	}
}
