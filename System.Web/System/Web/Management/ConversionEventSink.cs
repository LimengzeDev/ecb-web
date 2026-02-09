using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Web.Management
{
	// Token: 0x02000174 RID: 372
	internal class ConversionEventSink : ITypeLibExporterNotifySink
	{
		// Token: 0x060014A2 RID: 5282 RVA: 0x00003A85 File Offset: 0x00001C85
		public void ReportEvent(ExporterEventKind eventKind, int eventCode, string eventMsg)
		{
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public object ResolveRef(Assembly assemblyReference)
		{
			return null;
		}
	}
}
