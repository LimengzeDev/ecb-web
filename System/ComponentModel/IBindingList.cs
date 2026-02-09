using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000556 RID: 1366
	public interface IBindingList : IList, ICollection, IEnumerable
	{
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06003352 RID: 13138
		bool AllowNew { get; }

		// Token: 0x06003353 RID: 13139
		object AddNew();

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06003354 RID: 13140
		bool AllowEdit { get; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06003355 RID: 13141
		bool AllowRemove { get; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06003356 RID: 13142
		bool SupportsChangeNotification { get; }

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06003357 RID: 13143
		bool SupportsSearching { get; }

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06003358 RID: 13144
		bool SupportsSorting { get; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06003359 RID: 13145
		bool IsSorted { get; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x0600335A RID: 13146
		PropertyDescriptor SortProperty { get; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600335B RID: 13147
		ListSortDirection SortDirection { get; }

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600335C RID: 13148
		// (remove) Token: 0x0600335D RID: 13149
		event ListChangedEventHandler ListChanged;

		// Token: 0x0600335E RID: 13150
		void AddIndex(PropertyDescriptor property);

		// Token: 0x0600335F RID: 13151
		void ApplySort(PropertyDescriptor property, ListSortDirection direction);

		// Token: 0x06003360 RID: 13152
		int Find(PropertyDescriptor property, object key);

		// Token: 0x06003361 RID: 13153
		void RemoveIndex(PropertyDescriptor property);

		// Token: 0x06003362 RID: 13154
		void RemoveSort();
	}
}
