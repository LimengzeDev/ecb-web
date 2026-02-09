using System;

namespace System.ComponentModel
{
	// Token: 0x02000568 RID: 1384
	[__DynamicallyInvokable]
	public interface INotifyPropertyChanged
	{
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060033A6 RID: 13222
		// (remove) Token: 0x060033A7 RID: 13223
		[__DynamicallyInvokable]
		event PropertyChangedEventHandler PropertyChanged;
	}
}
