using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000275 RID: 629
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents_SinkHelper : ApplicationEvents
	{
		// Token: 0x06001C1B RID: 7195 RVA: 0x00002620 File Offset: 0x00001620
		internal ApplicationEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
		}

		// Token: 0x04000BE8 RID: 3048
		public int m_dwCookie;
	}
}
