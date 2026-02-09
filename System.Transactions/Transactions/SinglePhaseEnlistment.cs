using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200004A RID: 74
	public class SinglePhaseEnlistment : Enlistment
	{
		// Token: 0x06000265 RID: 613 RVA: 0x0000E678 File Offset: 0x0000DA78
		internal SinglePhaseEnlistment(InternalEnlistment enlistment) : base(enlistment)
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000E68C File Offset: 0x0000DA8C
		public void Aborted()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Aborted");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.Aborted);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.Aborted(this.internalEnlistment, null);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Aborted");
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000E748 File Offset: 0x0000DB48
		public void Aborted(Exception e)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Aborted");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.Aborted);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.Aborted(this.internalEnlistment, e);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Aborted");
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000E804 File Offset: 0x0000DC04
		public void Committed()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Committed");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.Committed);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.Committed(this.internalEnlistment);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.Committed");
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000E8B8 File Offset: 0x0000DCB8
		public void InDoubt()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.InDoubt");
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				if (DiagnosticTrace.Warning)
				{
					EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.InDoubt);
				}
				this.internalEnlistment.State.InDoubt(this.internalEnlistment, null);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.InDoubt");
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000E974 File Offset: 0x0000DD74
		public void InDoubt(Exception e)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.InDoubt");
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				if (DiagnosticTrace.Warning)
				{
					EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.InDoubt);
				}
				this.internalEnlistment.State.InDoubt(this.internalEnlistment, e);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "SinglePhaseEnlistment.InDoubt");
			}
		}
	}
}
