using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000051 RID: 81
	public class ErrorContext
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		internal ErrorContext(object originalObject, object member, Exception error)
		{
			this.OriginalObject = originalObject;
			this.Member = member;
			this.Error = error;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00010EE0 File Offset: 0x0000F0E0
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		public Exception Error { get; private set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00010EF4 File Offset: 0x0000F0F4
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00010EFC File Offset: 0x0000F0FC
		public object OriginalObject { get; private set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00010F08 File Offset: 0x0000F108
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00010F10 File Offset: 0x0000F110
		public object Member { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00010F1C File Offset: 0x0000F11C
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00010F24 File Offset: 0x0000F124
		public bool Handled { get; set; }
	}
}
