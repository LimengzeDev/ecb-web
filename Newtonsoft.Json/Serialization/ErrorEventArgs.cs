using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000046 RID: 70
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000B030 File Offset: 0x00009230
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x0000B038 File Offset: 0x00009238
		public object CurrentObject { get; private set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000B041 File Offset: 0x00009241
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000B049 File Offset: 0x00009249
		public ErrorContext ErrorContext { get; private set; }

		// Token: 0x060002C3 RID: 707 RVA: 0x0000B052 File Offset: 0x00009252
		public ErrorEventArgs(object currentObject, ErrorContext errorContext)
		{
			this.CurrentObject = currentObject;
			this.ErrorContext = errorContext;
		}
	}
}
