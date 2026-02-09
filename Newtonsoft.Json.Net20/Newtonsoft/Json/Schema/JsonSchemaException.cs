using System;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000041 RID: 65
	public class JsonSchemaException : Exception
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000F120 File Offset: 0x0000D320
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000F128 File Offset: 0x0000D328
		public int LineNumber { get; private set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000F134 File Offset: 0x0000D334
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000F13C File Offset: 0x0000D33C
		public int LinePosition { get; private set; }

		// Token: 0x060003BC RID: 956 RVA: 0x0000F148 File Offset: 0x0000D348
		public JsonSchemaException()
		{
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000F150 File Offset: 0x0000D350
		public JsonSchemaException(string message) : base(message)
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000F15C File Offset: 0x0000D35C
		public JsonSchemaException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000F168 File Offset: 0x0000D368
		internal JsonSchemaException(string message, Exception innerException, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}
	}
}
