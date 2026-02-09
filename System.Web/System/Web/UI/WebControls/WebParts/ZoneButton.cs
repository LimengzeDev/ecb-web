using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005BB RID: 1467
	[SupportsEventValidation]
	internal sealed class ZoneButton : Button
	{
		// Token: 0x06004A8F RID: 19087 RVA: 0x000F7CE7 File Offset: 0x000F5EE7
		public ZoneButton(WebZone owner, string eventArgument)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._eventArgument = eventArgument;
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06004A90 RID: 19088 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06004A91 RID: 19089 RVA: 0x0004DA10 File Offset: 0x0004BC10
		[DefaultValue(false)]
		public override bool UseSubmitBehavior
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x000F7D0C File Offset: 0x000F5F0C
		protected override PostBackOptions GetPostBackOptions()
		{
			if (!string.IsNullOrEmpty(this._eventArgument) && this._owner.Page != null)
			{
				return new PostBackOptions(this._owner, this._eventArgument)
				{
					ClientSubmit = true
				};
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x04002813 RID: 10259
		private WebZone _owner;

		// Token: 0x04002814 RID: 10260
		private string _eventArgument;
	}
}
