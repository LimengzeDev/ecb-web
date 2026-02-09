using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000548 RID: 1352
	internal interface IWebPartMenuUser
	{
		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060044DB RID: 17627
		Style CheckImageStyle { get; }

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060044DC RID: 17628
		string CheckImageUrl { get; }

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060044DD RID: 17629
		string ClientID { get; }

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060044DE RID: 17630
		Style ItemHoverStyle { get; }

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060044DF RID: 17631
		Style ItemStyle { get; }

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060044E0 RID: 17632
		Style LabelHoverStyle { get; }

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060044E1 RID: 17633
		string LabelImageUrl { get; }

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060044E2 RID: 17634
		Style LabelStyle { get; }

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060044E3 RID: 17635
		string LabelText { get; }

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060044E4 RID: 17636
		WebPartMenuStyle MenuPopupStyle { get; }

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060044E5 RID: 17637
		Page Page { get; }

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060044E6 RID: 17638
		string PopupImageUrl { get; }

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060044E7 RID: 17639
		string PostBackTarget { get; }

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060044E8 RID: 17640
		IUrlResolutionService UrlResolver { get; }

		// Token: 0x060044E9 RID: 17641
		void OnBeginRender(HtmlTextWriter writer);

		// Token: 0x060044EA RID: 17642
		void OnEndRender(HtmlTextWriter writer);
	}
}
