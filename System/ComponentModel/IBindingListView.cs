using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000557 RID: 1367
	public interface IBindingListView : IBindingList, IList, ICollection, IEnumerable
	{
		// Token: 0x06003363 RID: 13155
		void ApplySort(ListSortDescriptionCollection sorts);

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06003364 RID: 13156
		// (set) Token: 0x06003365 RID: 13157
		string Filter { get; set; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06003366 RID: 13158
		ListSortDescriptionCollection SortDescriptions { get; }

		// Token: 0x06003367 RID: 13159
		void RemoveFilter();

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06003368 RID: 13160
		bool SupportsAdvancedSorting { get; }

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06003369 RID: 13161
		bool SupportsFiltering { get; }
	}
}
