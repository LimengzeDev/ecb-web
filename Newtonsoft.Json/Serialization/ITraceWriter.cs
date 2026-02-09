using System;
using System.Diagnostics;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000030 RID: 48
	public interface ITraceWriter
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600019E RID: 414
		TraceLevel LevelFilter { get; }

		// Token: 0x0600019F RID: 415
		void Trace(TraceLevel level, string message, Exception ex);
	}
}
