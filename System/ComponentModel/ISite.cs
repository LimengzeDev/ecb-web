using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x02000574 RID: 1396
	[ComVisible(true)]
	public interface ISite : IServiceProvider
	{
		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060033D1 RID: 13265
		IComponent Component { get; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060033D2 RID: 13266
		IContainer Container { get; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060033D3 RID: 13267
		bool DesignMode { get; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060033D4 RID: 13268
		// (set) Token: 0x060033D5 RID: 13269
		string Name { get; set; }
	}
}
