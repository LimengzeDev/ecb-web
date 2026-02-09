using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000049 RID: 73
	public class PreparingEnlistment : Enlistment
	{
		// Token: 0x06000260 RID: 608 RVA: 0x0000E380 File Offset: 0x0000D780
		internal PreparingEnlistment(InternalEnlistment enlistment) : base(enlistment)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000E394 File Offset: 0x0000D794
		public void Prepared()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.Prepared");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.Prepared);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.Prepared(this.internalEnlistment);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.Prepared");
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000E448 File Offset: 0x0000D848
		public void ForceRollback()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.ForceRollback);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.ForceRollback(this.internalEnlistment, null);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000E504 File Offset: 0x0000D904
		public void ForceRollback(Exception e)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.ForceRollback);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.ForceRollback(this.internalEnlistment, e);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000E5C0 File Offset: 0x0000D9C0
		public byte[] RecoveryInformation()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.RecoveryInformation");
			}
			byte[] result;
			try
			{
				object syncRoot = this.internalEnlistment.SyncRoot;
				lock (syncRoot)
				{
					result = this.internalEnlistment.State.RecoveryInformation(this.internalEnlistment);
				}
			}
			finally
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.RecoveryInformation");
				}
			}
			return result;
		}
	}
}
