using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000052 RID: 82
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00010F30 File Offset: 0x0000F130
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00010F38 File Offset: 0x0000F138
		public object CurrentObject { get; private set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00010F44 File Offset: 0x0000F144
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00010F4C File Offset: 0x0000F14C
		public ErrorContext ErrorContext { get; private set; }

		// Token: 0x0600043D RID: 1085 RVA: 0x00010F58 File Offset: 0x0000F158
		public ErrorEventArgs(object currentObject, ErrorContext errorContext)
		{
			this.CurrentObject = currentObject;
			this.ErrorContext = errorContext;
		}
	}
}
