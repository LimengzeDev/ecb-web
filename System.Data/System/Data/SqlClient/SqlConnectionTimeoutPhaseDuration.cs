using System;
using System.Diagnostics;

namespace System.Data.SqlClient
{
	// Token: 0x020001C2 RID: 450
	internal class SqlConnectionTimeoutPhaseDuration
	{
		// Token: 0x06001B9C RID: 7068 RVA: 0x000C2570 File Offset: 0x000C1970
		internal void StartCapture()
		{
			this.swDuration.Start();
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x000C2588 File Offset: 0x000C1988
		internal void StopCapture()
		{
			if (this.swDuration.IsRunning)
			{
				this.swDuration.Stop();
			}
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x000C25B0 File Offset: 0x000C19B0
		internal long GetMilliSecondDuration()
		{
			return this.swDuration.ElapsedMilliseconds;
		}

		// Token: 0x04001000 RID: 4096
		private Stopwatch swDuration = new Stopwatch();
	}
}
