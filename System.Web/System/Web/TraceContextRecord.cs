using System;

namespace System.Web
{
	// Token: 0x02000103 RID: 259
	public sealed class TraceContextRecord
	{
		// Token: 0x06000F7A RID: 3962 RVA: 0x0002D79A File Offset: 0x0002B99A
		public TraceContextRecord(string category, string msg, bool isWarning, Exception errorInfo)
		{
			this._category = category;
			this._message = msg;
			this._isWarning = isWarning;
			this._errorInfo = errorInfo;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0002D7BF File Offset: 0x0002B9BF
		public string Category
		{
			get
			{
				return this._category;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0002D7C7 File Offset: 0x0002B9C7
		public Exception ErrorInfo
		{
			get
			{
				return this._errorInfo;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0002D7CF File Offset: 0x0002B9CF
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0002D7D7 File Offset: 0x0002B9D7
		public bool IsWarning
		{
			get
			{
				return this._isWarning;
			}
		}

		// Token: 0x040005EE RID: 1518
		private string _category;

		// Token: 0x040005EF RID: 1519
		private string _message;

		// Token: 0x040005F0 RID: 1520
		private Exception _errorInfo;

		// Token: 0x040005F1 RID: 1521
		private bool _isWarning;
	}
}
