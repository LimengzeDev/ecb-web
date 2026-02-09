using System;
using System.Diagnostics.Tracing;

namespace System.Web
{
	// Token: 0x0200001B RID: 27
	[EventData(Name = "TargetFrameworkSet")]
	internal struct TargetFrameworkTelemetryData
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003D9F File Offset: 0x00001F9F
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00003DA7 File Offset: 0x00001FA7
		public string AppID { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003DB0 File Offset: 0x00001FB0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00003DB8 File Offset: 0x00001FB8
		public string TargetFramework { get; set; }
	}
}
