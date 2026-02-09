using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003AF RID: 943
	[SupportsEventValidation]
	internal sealed class DataControlButton : Button
	{
		// Token: 0x06002D90 RID: 11664 RVA: 0x00095054 File Offset: 0x00093254
		internal DataControlButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002D91 RID: 11665 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06002D92 RID: 11666 RVA: 0x00095063 File Offset: 0x00093263
		public override bool CausesValidation
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("CannotSetValidationOnDataControlButtons"));
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002D93 RID: 11667 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06002D94 RID: 11668 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override bool UseSubmitBehavior
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x00095074 File Offset: 0x00093274
		protected sealed override PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions;
			if (this._container != null)
			{
				postBackOptions = this._container.GetPostBackOptions(this);
				if (this.Page != null)
				{
					postBackOptions.ClientSubmit = true;
				}
			}
			else
			{
				postBackOptions = base.GetPostBackOptions();
			}
			return postBackOptions;
		}

		// Token: 0x04001F92 RID: 8082
		private IPostBackContainer _container;
	}
}
