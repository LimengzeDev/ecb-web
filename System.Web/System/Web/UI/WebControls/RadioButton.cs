using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A7 RID: 1191
	[Designer("System.Web.UI.Design.WebControls.CheckBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class RadioButton : CheckBox, IPostBackDataHandler
	{
		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x000C1A20 File Offset: 0x000BFC20
		// (set) Token: 0x06003BA1 RID: 15265 RVA: 0x000C1A4D File Offset: 0x000BFC4D
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("RadioButton_GroupName")]
		[Themeable(false)]
		public virtual string GroupName
		{
			get
			{
				string text = (string)this.ViewState["GroupName"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["GroupName"] = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06003BA2 RID: 15266 RVA: 0x000C1A60 File Offset: 0x000BFC60
		internal string UniqueGroupName
		{
			get
			{
				if (this._uniqueGroupName == null)
				{
					string text = this.GroupName;
					string uniqueID = this.UniqueID;
					if (uniqueID != null)
					{
						int num = uniqueID.LastIndexOf(base.IdSeparator);
						if (num >= 0)
						{
							if (text.Length > 0)
							{
								text = uniqueID.Substring(0, num + 1) + text;
							}
							else if (this.NamingContainer is RadioButtonList)
							{
								text = uniqueID.Substring(0, num);
							}
						}
						if (text.Length == 0)
						{
							text = uniqueID;
						}
					}
					this._uniqueGroupName = text;
				}
				return this._uniqueGroupName;
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06003BA3 RID: 15267 RVA: 0x000C1AE0 File Offset: 0x000BFCE0
		internal string ValueAttribute
		{
			get
			{
				string text = base.Attributes["value"];
				if (text == null)
				{
					base.EnsureID();
					if (this.ID != null)
					{
						text = this.ID;
					}
					else
					{
						text = this.UniqueID;
					}
				}
				return text;
			}
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x0008DF86 File Offset: 0x0008C186
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x000C1B20 File Offset: 0x000BFD20
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.UniqueGroupName];
			bool result = false;
			if (text != null && text.Equals(this.ValueAttribute))
			{
				base.ValidateEvent(this.UniqueGroupName, text);
				if (!this.Checked)
				{
					this.Checked = true;
					result = true;
				}
			}
			else if (this.Checked)
			{
				this.Checked = false;
			}
			return result;
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x0008DFD0 File Offset: 0x0008C1D0
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x000C1B80 File Offset: 0x000BFD80
		protected override void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnCheckedChanged(EventArgs.Empty);
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x000C1BD2 File Offset: 0x000BFDD2
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !this.Checked && this.Enabled)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x000C1C00 File Offset: 0x000BFE00
		internal override void RenderInputTag(HtmlTextWriter writer, string clientID, string onClick)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, clientID);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "radio");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueGroupName);
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.ValueAttribute);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.UniqueGroupName, this.ValueAttribute);
			}
			if (this.Checked)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Checked, "checked");
			}
			if (!base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			if (this.AutoPostBack && !this.Checked && this.Page != null)
			{
				PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
				if (this.CausesValidation)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (this.Page.Form != null)
				{
					postBackOptions.AutoPostBack = true;
				}
				onClick = Util.MergeScript(onClick, this.Page.ClientScript.GetPostBackEventReference(postBackOptions));
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			else if (onClick != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
			}
			string accessKey = this.AccessKey;
			if (accessKey.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
			}
			int tabIndex = (int)this.TabIndex;
			if (tabIndex != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this._inputAttributes != null && this._inputAttributes.Count != 0)
			{
				this._inputAttributes.AddAttributes(writer);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		// Token: 0x04002346 RID: 9030
		private string _uniqueGroupName;
	}
}
