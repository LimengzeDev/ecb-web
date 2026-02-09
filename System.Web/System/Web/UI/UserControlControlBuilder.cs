using System;

namespace System.Web.UI
{
	// Token: 0x0200031D RID: 797
	public class UserControlControlBuilder : ControlBuilder
	{
		// Token: 0x06002515 RID: 9493 RVA: 0x0007A614 File Offset: 0x00078814
		public override object BuildObject()
		{
			object obj = base.BuildObject();
			if (base.InDesigner)
			{
				IUserControlDesignerAccessor userControlDesignerAccessor = (IUserControlDesignerAccessor)obj;
				userControlDesignerAccessor.TagName = base.TagName;
				if (this._innerText != null)
				{
					userControlDesignerAccessor.InnerText = this._innerText;
				}
			}
			return obj;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x00075972 File Offset: 0x00073B72
		public override bool NeedsTagInnerText()
		{
			return base.InDesigner;
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x0007A658 File Offset: 0x00078858
		public override void SetTagInnerText(string text)
		{
			this._innerText = text;
		}

		// Token: 0x04001D6B RID: 7531
		private string _innerText;
	}
}
