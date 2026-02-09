using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000437 RID: 1079
	public class HyperLinkField : DataControlField
	{
		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003452 RID: 13394 RVA: 0x000AA33C File Offset: 0x000A853C
		// (set) Token: 0x06003453 RID: 13395 RVA: 0x000AA374 File Offset: 0x000A8574
		[WebCategory("Data")]
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebSysDescription("HyperLinkField_DataNavigateUrlFields")]
		public virtual string[] DataNavigateUrlFields
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlFields"];
				if (obj != null)
				{
					return (string[])((string[])obj).Clone();
				}
				return new string[0];
			}
			set
			{
				string[] arr = base.ViewState["DataNavigateUrlFields"] as string[];
				if (!this.StringArraysEqual(arr, value))
				{
					if (value != null)
					{
						base.ViewState["DataNavigateUrlFields"] = (string[])value.Clone();
					}
					else
					{
						base.ViewState["DataNavigateUrlFields"] = null;
					}
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003454 RID: 13396 RVA: 0x000AA3D8 File Offset: 0x000A85D8
		// (set) Token: 0x06003455 RID: 13397 RVA: 0x000AA405 File Offset: 0x000A8605
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_DataNavigateUrlFormatString")]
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
				if (!object.Equals(value, base.ViewState["DataNavigateUrlFormatString"]))
				{
					base.ViewState["DataNavigateUrlFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003456 RID: 13398 RVA: 0x000AA438 File Offset: 0x000A8638
		// (set) Token: 0x06003457 RID: 13399 RVA: 0x00088535 File Offset: 0x00086735
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("HyperLinkField_DataTextField")]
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
				if (!object.Equals(value, base.ViewState["DataTextField"]))
				{
					base.ViewState["DataTextField"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x000AA468 File Offset: 0x000A8668
		// (set) Token: 0x06003459 RID: 13401 RVA: 0x00088595 File Offset: 0x00086795
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_DataTextFormatString")]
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
				if (!object.Equals(value, base.ViewState["DataTextFormatString"]))
				{
					base.ViewState["DataTextFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x0600345A RID: 13402 RVA: 0x000AA498 File Offset: 0x000A8698
		// (set) Token: 0x0600345B RID: 13403 RVA: 0x000AA4C5 File Offset: 0x000A86C5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("HyperLinkField_NavigateUrl")]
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
				if (!object.Equals(value, base.ViewState["NavigateUrl"]))
				{
					base.ViewState["NavigateUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x000AA4F8 File Offset: 0x000A86F8
		// (set) Token: 0x0600345D RID: 13405 RVA: 0x000AA525 File Offset: 0x000A8725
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
				if (!object.Equals(value, base.ViewState["Target"]))
				{
					base.ViewState["Target"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x000AA558 File Offset: 0x000A8758
		// (set) Token: 0x0600345F RID: 13407 RVA: 0x000AA585 File Offset: 0x000A8785
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_Text")]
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
				if (!object.Equals(value, base.ViewState["Text"]))
				{
					base.ViewState["Text"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x000AA5B8 File Offset: 0x000A87B8
		protected override void CopyProperties(DataControlField newField)
		{
			((HyperLinkField)newField).DataNavigateUrlFields = this.DataNavigateUrlFields;
			((HyperLinkField)newField).DataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
			((HyperLinkField)newField).DataTextField = this.DataTextField;
			((HyperLinkField)newField).DataTextFormatString = this.DataTextFormatString;
			((HyperLinkField)newField).NavigateUrl = this.NavigateUrl;
			((HyperLinkField)newField).Target = this.Target;
			((HyperLinkField)newField).Text = this.Text;
			base.CopyProperties(newField);
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000AA643 File Offset: 0x000A8843
		protected override DataControlField CreateField()
		{
			return new HyperLinkField();
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000AA64C File Offset: 0x000A884C
		protected virtual string FormatDataNavigateUrlValue(object[] dataUrlValues)
		{
			string result = string.Empty;
			if (dataUrlValues != null)
			{
				string dataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
				if (dataNavigateUrlFormatString.Length == 0)
				{
					if (dataUrlValues.Length != 0 && !DataBinder.IsNull(dataUrlValues[0]))
					{
						result = dataUrlValues[0].ToString();
					}
				}
				else
				{
					result = string.Format(CultureInfo.CurrentCulture, dataNavigateUrlFormatString, dataUrlValues);
				}
			}
			return result;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000AA698 File Offset: 0x000A8898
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

		// Token: 0x06003464 RID: 13412 RVA: 0x000AA6E2 File Offset: 0x000A88E2
		public override bool Initialize(bool enableSorting, Control control)
		{
			base.Initialize(enableSorting, control);
			this.textFieldDesc = null;
			this.urlFieldDescs = null;
			return false;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000AA6FC File Offset: 0x000A88FC
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = this.Text;
				hyperLink.NavigateUrl = this.NavigateUrl;
				hyperLink.Target = this.Target;
				if ((rowState & DataControlRowState.Insert) == DataControlRowState.Normal && base.Visible)
				{
					if (this.DataNavigateUrlFields.Length != 0 || this.DataTextField.Length != 0)
					{
						hyperLink.DataBinding += this.OnDataBindField;
					}
					cell.Controls.Add(hyperLink);
				}
			}
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000AA784 File Offset: 0x000A8984
		private void OnDataBindField(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			Control namingContainer = hyperLink.NamingContainer;
			if (namingContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(namingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (this.textFieldDesc == null && this.urlFieldDescs == null)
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
				string[] dataNavigateUrlFields = this.DataNavigateUrlFields;
				int num = dataNavigateUrlFields.Length;
				this.urlFieldDescs = new PropertyDescriptor[num];
				for (int i = 0; i < num; i++)
				{
					text = dataNavigateUrlFields[i];
					if (text.Length != 0)
					{
						this.urlFieldDescs[i] = properties.Find(text, true);
						if (this.urlFieldDescs[i] == null && !base.DesignMode)
						{
							throw new HttpException(SR.GetString("Field_Not_Found", new object[]
							{
								text
							}));
						}
					}
				}
			}
			string text2 = string.Empty;
			if (this.textFieldDesc != null && dataItem != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text2 = this.FormatDataTextValue(value);
			}
			if (base.DesignMode && this.DataTextField.Length != 0 && text2.Length == 0)
			{
				text2 = SR.GetString("Sample_Databound_Text");
			}
			if (text2.Length > 0)
			{
				hyperLink.Text = text2;
			}
			int num2 = this.urlFieldDescs.Length;
			string text3 = string.Empty;
			if (this.urlFieldDescs != null && num2 > 0 && dataItem != null)
			{
				object[] array = new object[num2];
				for (int j = 0; j < num2; j++)
				{
					if (this.urlFieldDescs[j] != null)
					{
						array[j] = this.urlFieldDescs[j].GetValue(dataItem);
					}
				}
				string text4 = this.FormatDataNavigateUrlValue(array);
				if (!CrossSiteScriptingValidation.IsDangerousUrl(text4))
				{
					text3 = text4;
				}
			}
			if (base.DesignMode && this.DataNavigateUrlFields.Length != 0 && text3.Length == 0)
			{
				text3 = "url";
			}
			if (text3.Length > 0)
			{
				hyperLink.NavigateUrl = text3;
			}
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000AA9C4 File Offset: 0x000A8BC4
		private bool StringArraysEqual(string[] arr1, string[] arr2)
		{
			if (arr1 == null && arr2 == null)
			{
				return true;
			}
			if (arr1 == null || arr2 == null)
			{
				return false;
			}
			if (arr1.Length != arr2.Length)
			{
				return false;
			}
			for (int i = 0; i < arr1.Length; i++)
			{
				if (!string.Equals(arr1[i], arr2[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04002197 RID: 8599
		private PropertyDescriptor textFieldDesc;

		// Token: 0x04002198 RID: 8600
		private PropertyDescriptor[] urlFieldDescs;
	}
}
