using System;

namespace System.Web.UI
{
	// Token: 0x020002A7 RID: 679
	public interface IHierarchyData
	{
		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001F97 RID: 8087
		bool HasChildren { get; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001F98 RID: 8088
		string Path { get; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001F99 RID: 8089
		object Item { get; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001F9A RID: 8090
		string Type { get; }

		// Token: 0x06001F9B RID: 8091
		IHierarchicalEnumerable GetChildren();

		// Token: 0x06001F9C RID: 8092
		IHierarchyData GetParent();
	}
}
