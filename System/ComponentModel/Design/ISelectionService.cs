using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F4 RID: 1524
	[ComVisible(true)]
	public interface ISelectionService
	{
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06003837 RID: 14391
		object PrimarySelection { get; }

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003838 RID: 14392
		int SelectionCount { get; }

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06003839 RID: 14393
		// (remove) Token: 0x0600383A RID: 14394
		event EventHandler SelectionChanged;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x0600383B RID: 14395
		// (remove) Token: 0x0600383C RID: 14396
		event EventHandler SelectionChanging;

		// Token: 0x0600383D RID: 14397
		bool GetComponentSelected(object component);

		// Token: 0x0600383E RID: 14398
		ICollection GetSelectedComponents();

		// Token: 0x0600383F RID: 14399
		void SetSelectedComponents(ICollection components);

		// Token: 0x06003840 RID: 14400
		void SetSelectedComponents(ICollection components, SelectionTypes selectionType);
	}
}
