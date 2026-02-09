using System;

namespace System.ComponentModel
{
	// Token: 0x0200055E RID: 1374
	public interface IDataErrorInfo
	{
		// Token: 0x17000C96 RID: 3222
		string this[string columnName]
		{
			get;
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x0600338F RID: 13199
		string Error { get; }
	}
}
