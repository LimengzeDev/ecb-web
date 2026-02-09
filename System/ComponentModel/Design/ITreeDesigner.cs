using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F6 RID: 1526
	public interface ITreeDesigner : IDesigner, IDisposable
	{
		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06003847 RID: 14407
		ICollection Children { get; }

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06003848 RID: 14408
		IDesigner Parent { get; }
	}
}
