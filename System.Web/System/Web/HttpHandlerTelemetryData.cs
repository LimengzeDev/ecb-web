using System;
using System.Diagnostics.Tracing;

namespace System.Web
{
	// Token: 0x0200001C RID: 28
	[EventData(Name = "HandlerMapped")]
	internal struct HttpHandlerTelemetryData
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00003DC1 File Offset: 0x00001FC1
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00003DC9 File Offset: 0x00001FC9
		public string AppID { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003DD2 File Offset: 0x00001FD2
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003DDA File Offset: 0x00001FDA
		public string HttpHandlerType { get; set; }
	}
}
