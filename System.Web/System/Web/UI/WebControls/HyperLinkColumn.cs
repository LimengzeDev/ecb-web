using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000436 RID: 1078
	public class HyperLinkColumn : DataGridColumn
	{
		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600343E RID: 13374 RVA: 0x000A9ED4 File Offset: 0x000A80D4
		// (set) Token: 0x0600343F RID: 13375 RVA: 0x000A9F01 File Offset: 0x000A8101
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_DataNavigateUrlField")]
		public virtual string DataNavigateUrlField
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataNavigateUrlField"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06003440 RID: 13376 RVA: 0x000A9F1C File Offset: 0x000A811C
		// (set) Token: 0x06003441 RID: 13377 RVA: 0x000A9F49 File Offset: 0x000A8149
		[WebCategory("Data")]
		[DefaultValue("")]
		[Description("The formatting applied to the value bound to the NavigateUrl property.")]
		public virtual string DataNavigateUrlFormatString
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataNavigateUrlFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003442 RID: 13378 RVA: 0x000A9F64 File Offset: 0x000A8164
		// (set) Token: 0x06003443 RID: 13379 RVA: 0x000881C1 File Offset: 0x000863C1
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_DataTextField")]
		public virtual string DataTextField
		{
			get
			{
				object obj = base.ViewState["DataTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataTextField"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003444 RID: 13380 RVA: 0x000A9F94 File Offset: 0x000A8194
		// (set) Token: 0x06003445 RID: 13381 RVA: 0x00088209 File Offset: 0x00086409
		[WebCategory("Data")]
		[DefaultValue("")]
		[Description("The formatting applied to the value bound to the Text property.")]
		public virtual string DataTextFormatString
		{
			get
			{
				object obj = base.ViewState["DataTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataTextFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003446 RID: 13382 RVA: 0x000A9FC4 File Offset: 0x000A81C4
		// (set) Token: 0x06003447 RID: 13383 RVA: 0x000A9FF1 File Offset: 0x000A81F1
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("HyperLinkColumn_NavigateUrl")]
		public virtual string NavigateUrl
		{
			get
			{
				object obj = base.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["NavigateUrl"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003448 RID: 13384 RVA: 0x000AA00C File Offset: 0x000A820C
		// (set) Token: 0x06003449 RID: 13385 RVA: 0x000AA039 File Offset: 0x000A8239
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[TypeConverter(typeof(TargetConverter))]
		[WebSysDescription("HyperLink_Target")]
		public virtual string Target
		{
			get
			{
				object obj = base.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Target"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x0600344A RID: 13386 RVA: 0x000AA054 File Offset: 0x000A8254
		// (set) Token: 0x0600344B RID: 13387 RVA: 0x000AA081 File Offset: 0x000A8281
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_Text")]
		public virtual string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Text"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x000AA09C File Offset: 0x000A829C
		protected virtual string FormatDataNavigateUrlValue(object dataUrlValue)
		{
			string result = string.Empty;
			if (!DataBinder.IsNull(dataUrlValue))
			{
				string dataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
				if (dataNavigateUrlFormatString.Length == 0)
				{
					result = dataUrlValue.ToString();
				}
				else
				{
					result = string.Format(CultureInfo.CurrentCulture, dataNavigateUrlFormatString, new object[]
					{
						dataUrlValue
					});
				}
			}
			return result;
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x000AA0E8 File Offset: 0x000A82E8
		protected virtual string FormatDataTextValue(object dataTextValue)
		{
			string result = string.Empty;
			if (!DataBinder.IsNull(dataTextValue))
			{
				string dataTextFormatString = this.DataTextFormatString;
				if (dataTextFormatString.Length == 0)
				{
					result = dataTextValue.ToString();
				}
				else
				{
					result = string.Format(CultureInfo.CurrentCulture, dataTextFormatString, new object[]
					{
						dataTextValue
					});
				}
			}
			return result;
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x000AA132 File Offset: 0x000A8332
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
			this.urlFieldDesc = null;
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x000AA148 File Offset: 0x000A8348
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = this.Text;
				hyperLink.NavigateUrl = this.NavigateUrl;
				hyperLink.Target = this.Target;
				if (this.DataNavigateUrlField.Length != 0 || this.DataTextField.Length != 0)
				{
					hyperLink.DataBinding += this.OnDataBindColumn;
				}
				cell.Controls.Add(hyperLink);
			}
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x000AA1C8 File Offset: 0x000A83C8
		private void OnDataBindColumn(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			DataGridItem dataGridItem = (DataGridItem)hyperLink.NamingContainer;
			object dataItem = dataGridItem.DataItem;
			if (this.textFieldDesc == null && this.urlFieldDesc == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
				string text = this.DataTextField;
				if (text.Length != 0)
				{
					this.textFieldDesc = properties.Find(text, true);
					if (this.textFieldDesc == null && !base.DesignMode)
					{
						throw new HttpException(SR.GetString("Field_Not_Found", new object[]
						{
							text
						}));
					}
				}
				text = this.DataNavigateUrlField;
				if (text.Length != 0)
				{
					this.urlFieldDesc = properties.Find(text, true);
					if (this.urlFieldDesc == null && !base.DesignMode)
					{
						throw new HttpException(SR.GetString("Field_Not_Found", new object[]
						{
							text
						}));
					}
				}
			}
			if (this.textFieldDesc != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				string text2 = this.FormatDataTextValue(value);
				hyperLink.Text = text2;
			}
			else if (base.DesignMode && this.DataTextField.Length != 0)
			{
				hyperLink.Text = SR.GetString("Sample_Databound_Text");
			}
			if (this.urlFieldDesc != null)
			{
				object value2 = this.urlFieldDesc.GetValue(dataItem);
				string navigateUrl = this.FormatDataNavigateUrlValue(value2);
				hyperLink.NavigateUrl = navigateUrl;
				return;
			}
			if (base.DesignMode && this.DataNavigateUrlField.Length != 0)
			{
				hyperLink.NavigateUrl = "url";
			}
		}

		// Token: 0x04002195 RID: 8597
		private PropertyDescriptor textFieldDesc;

		// Token: 0x04002196 RID: 8598
		private PropertyDescriptor urlFieldDesc;
	}
}
