using System;

namespace System.ComponentModel
{
	// Token: 0x0200055F RID: 1375
	[__DynamicallyInvokable]
	public interface IEditableObject
	{
		// Token: 0x06003390 RID: 13200
		[__DynamicallyInvokable]
		void BeginEdit();

		// Token: 0x06003391 RID: 13201
		[__DynamicallyInvokable]
		void EndEdit();

		// Token: 0x06003392 RID: 13202
		[__DynamicallyInvokable]
		void CancelEdit();
	}
}
