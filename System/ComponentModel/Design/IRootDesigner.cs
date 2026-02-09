using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F3 RID: 1523
	[ComVisible(true)]
	public interface IRootDesigner : IDesigner, IDisposable
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06003835 RID: 14389
		ViewTechnology[] SupportedTechnologies { get; }

		// Token: 0x06003836 RID: 14390
		object GetView(ViewTechnology technology);
	}
}
