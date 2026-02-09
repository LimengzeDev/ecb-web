using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B6 RID: 950
	[SupportsEventValidation]
	internal sealed class DataControlImageButton : ImageButton
	{
		// Token: 0x06002DEC RID: 11756 RVA: 0x00095EC2 File Offset: 0x000940C2
		internal DataControlImageButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x00095063 File Offset: 0x00093263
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

		// Token: 0x06002DEF RID: 11759 RVA: 0x00095ED1 File Offset: 0x000940D1
		internal void EnableCallback(string argument)
		{
			this._enableCallback = true;
			this._callbackArgument = argument;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x00095EE1 File Offset: 0x000940E1
		protected sealed override PostBackOptions GetPostBackOptions()
		{
			if (this._container != null)
			{
				return this._container.GetPostBackOptions(this);
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x00095EFE File Offset: 0x000940FE
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetCallbackProperties();
			base.Render(writer);
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x00095F10 File Offset: 0x00094110
		private void SetCallbackProperties()
		{
			if (this._enableCallback)
			{
				ICallbackContainer callbackContainer = this._container as ICallbackContainer;
				if (callbackContainer != null)
				{
					string callbackScript = callbackContainer.GetCallbackScript(this, this._callbackArgument);
					if (!string.IsNullOrEmpty(callbackScript))
					{
						this.OnClientClick = callbackScript;
					}
				}
			}
		}

		// Token: 0x04001FB1 RID: 8113
		private IPostBackContainer _container;

		// Token: 0x04001FB2 RID: 8114
		private string _callbackArgument;

		// Token: 0x04001FB3 RID: 8115
		private bool _enableCallback;
	}
}
