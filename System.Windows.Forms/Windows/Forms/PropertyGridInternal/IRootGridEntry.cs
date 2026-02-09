using System;
using System.ComponentModel;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200048D RID: 1165
	public interface IRootGridEntry
	{
		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x06004E6D RID: 20077
		// (set) Token: 0x06004E6E RID: 20078
		AttributeCollection BrowsableAttributes { get; set; }

		// Token: 0x06004E6F RID: 20079
		void ResetBrowsableAttributes();

		// Token: 0x06004E70 RID: 20080
		void ShowCategories(bool showCategories);
	}
}
