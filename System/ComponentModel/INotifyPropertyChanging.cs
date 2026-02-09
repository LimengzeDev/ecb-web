using System;

namespace System.ComponentModel
{
	// Token: 0x02000569 RID: 1385
	[__DynamicallyInvokable]
	public interface INotifyPropertyChanging
	{
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x060033A8 RID: 13224
		// (remove) Token: 0x060033A9 RID: 13225
		[__DynamicallyInvokable]
		event PropertyChangingEventHandler PropertyChanging;
	}
}
