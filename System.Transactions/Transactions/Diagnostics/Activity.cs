using System;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000085 RID: 133
	internal class Activity : IDisposable
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x00014EC8 File Offset: 0x000142C8
		private Activity(ref Guid newGuid, bool emitTransfer)
		{
			this.emitTransfer = emitTransfer;
			if (DiagnosticTrace.ShouldCorrelate && newGuid != Guid.Empty)
			{
				this.newGuid = newGuid;
				this.oldGuid = DiagnosticTrace.GetActivityId();
				if (this.oldGuid != newGuid)
				{
					this.mustDispose = true;
					if (this.emitTransfer)
					{
						DiagnosticTrace.TraceTransfer(newGuid);
					}
					DiagnosticTrace.SetActivityId(newGuid);
				}
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00014F4C File Offset: 0x0001434C
		internal static Activity CreateActivity(Guid newGuid, bool emitTransfer)
		{
			Activity result = null;
			if (DiagnosticTrace.ShouldCorrelate && newGuid != Guid.Empty && newGuid != DiagnosticTrace.GetActivityId())
			{
				result = new Activity(ref newGuid, emitTransfer);
			}
			return result;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00014F88 File Offset: 0x00014388
		public void Dispose()
		{
			if (this.mustDispose)
			{
				this.mustDispose = false;
				if (this.emitTransfer)
				{
					DiagnosticTrace.TraceTransfer(this.oldGuid);
				}
				DiagnosticTrace.SetActivityId(this.oldGuid);
			}
		}

		// Token: 0x04000191 RID: 401
		private Guid oldGuid;

		// Token: 0x04000192 RID: 402
		private Guid newGuid;

		// Token: 0x04000193 RID: 403
		private bool emitTransfer;

		// Token: 0x04000194 RID: 404
		private bool mustDispose;
	}
}
