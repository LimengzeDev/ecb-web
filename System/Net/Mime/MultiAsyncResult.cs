using System;
using System.Threading;

namespace System.Net.Mime
{
	// Token: 0x0200024E RID: 590
	internal class MultiAsyncResult : LazyAsyncResult
	{
		// Token: 0x06001656 RID: 5718 RVA: 0x00073B7C File Offset: 0x00071D7C
		internal MultiAsyncResult(object context, AsyncCallback callback, object state) : base(context, state, callback)
		{
			this.context = context;
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x00073B8E File Offset: 0x00071D8E
		internal object Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00073B96 File Offset: 0x00071D96
		internal void Enter()
		{
			this.Increment();
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00073B9E File Offset: 0x00071D9E
		internal void Leave()
		{
			this.Decrement();
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00073BA6 File Offset: 0x00071DA6
		internal void Leave(object result)
		{
			base.Result = result;
			this.Decrement();
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00073BB5 File Offset: 0x00071DB5
		private void Decrement()
		{
			if (Interlocked.Decrement(ref this.outstanding) == -1)
			{
				base.InvokeCallback(base.Result);
			}
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00073BD1 File Offset: 0x00071DD1
		private void Increment()
		{
			Interlocked.Increment(ref this.outstanding);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00073BDF File Offset: 0x00071DDF
		internal void CompleteSequence()
		{
			this.Decrement();
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00073BE8 File Offset: 0x00071DE8
		internal static object End(IAsyncResult result)
		{
			MultiAsyncResult multiAsyncResult = (MultiAsyncResult)result;
			multiAsyncResult.InternalWaitForCompletion();
			return multiAsyncResult.Result;
		}

		// Token: 0x04001722 RID: 5922
		private int outstanding;

		// Token: 0x04001723 RID: 5923
		private object context;
	}
}
