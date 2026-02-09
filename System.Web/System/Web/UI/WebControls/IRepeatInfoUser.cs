using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000449 RID: 1097
	public interface IRepeatInfoUser
	{
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x0600350F RID: 13583
		bool HasHeader { get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06003510 RID: 13584
		bool HasFooter { get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06003511 RID: 13585
		bool HasSeparators { get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06003512 RID: 13586
		int RepeatedItemCount { get; }

		// Token: 0x06003513 RID: 13587
		Style GetItemStyle(ListItemType itemType, int repeatIndex);

		// Token: 0x06003514 RID: 13588
		void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer);
	}
}
