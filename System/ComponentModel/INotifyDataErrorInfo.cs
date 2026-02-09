using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000567 RID: 1383
	[__DynamicallyInvokable]
	public interface INotifyDataErrorInfo
	{
		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060033A2 RID: 13218
		[__DynamicallyInvokable]
		bool HasErrors { [__DynamicallyInvokable] get; }

		// Token: 0x060033A3 RID: 13219
		[__DynamicallyInvokable]
		IEnumerable GetErrors(string propertyName);

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060033A4 RID: 13220
		// (remove) Token: 0x060033A5 RID: 13221
		[__DynamicallyInvokable]
		event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
	}
}
