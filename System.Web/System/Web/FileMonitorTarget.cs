using System;

namespace System.Web
{
	// Token: 0x0200006E RID: 110
	internal sealed class FileMonitorTarget
	{
		// Token: 0x06000681 RID: 1665 RVA: 0x0000A90B File Offset: 0x00008B0B
		internal FileMonitorTarget(FileChangeEventHandler callback, string alias)
		{
			this.Callback = callback;
			this.Alias = alias;
			this.UtcStartMonitoring = DateTime.UtcNow;
			this._refs = 1;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0000A933 File Offset: 0x00008B33
		internal int AddRef()
		{
			this._refs++;
			return this._refs;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0000A949 File Offset: 0x00008B49
		internal int Release()
		{
			this._refs--;
			return this._refs;
		}

		// Token: 0x040001FB RID: 507
		internal readonly FileChangeEventHandler Callback;

		// Token: 0x040001FC RID: 508
		internal readonly string Alias;

		// Token: 0x040001FD RID: 509
		internal readonly DateTime UtcStartMonitoring;

		// Token: 0x040001FE RID: 510
		private int _refs;
	}
}
