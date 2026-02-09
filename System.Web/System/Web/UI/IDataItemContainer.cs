using System;

namespace System.Web.UI
{
	// Token: 0x0200029E RID: 670
	public interface IDataItemContainer : INamingContainer
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001F7F RID: 8063
		object DataItem { get; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001F80 RID: 8064
		int DataItemIndex { get; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001F81 RID: 8065
		int DisplayIndex { get; }
	}
}
