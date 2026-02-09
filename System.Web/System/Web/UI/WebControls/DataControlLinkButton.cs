using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B7 RID: 951
	[SupportsEventValidation]
	internal class DataControlLinkButton : LinkButton
	{
		// Token: 0x06002DF3 RID: 11763 RVA: 0x00095F51 File Offset: 0x00094151
		internal DataControlLinkButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x00095F60 File Offset: 0x00094160
		// (set) Token: 0x06002DF5 RID: 11765 RVA: 0x00095F72 File Offset: 0x00094172
		public override bool CausesValidation
		{
			get
			{
				return this._container == null && base.CausesValidation;
			}
			set
			{
				if (this._container != null)
				{
					throw new NotSupportedException(SR.GetString("CannotSetValidationOnDataControlButtons"));
				}
				base.CausesValidation = value;
			}
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x00095F93 File Offset: 0x00094193
		internal void EnableCallback(string argument)
		{
			this._enableCallback = true;
			this._callbackArgument = argument;
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x00095FA3 File Offset: 0x000941A3
		protected override PostBackOptions GetPostBackOptions()
		{
			if (this._container != null)
			{
				return this._container.GetPostBackOptions(this);
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x00095FC0 File Offset: 0x000941C0
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetCallbackProperties();
			this.SetForeColor();
			base.Render(writer);
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00095FD8 File Offset: 0x000941D8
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

		// Token: 0x06002DFA RID: 11770 RVA: 0x0009601C File Offset: 0x0009421C
		protected virtual void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 3; i++)
				{
					control = control.Parent;
					Color foreColor = ((WebControl)control).ForeColor;
					if (foreColor != Color.Empty)
					{
						this.ForeColor = foreColor;
						return;
					}
				}
			}
		}

		// Token: 0x04001FB4 RID: 8116
		private IPostBackContainer _container;

		// Token: 0x04001FB5 RID: 8117
		private string _callbackArgument;

		// Token: 0x04001FB6 RID: 8118
		private bool _enableCallback;
	}
}
