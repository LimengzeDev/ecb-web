using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000443 RID: 1091
	public class ImageField : DataControlField
	{
		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060034D4 RID: 13524 RVA: 0x000AB60C File Offset: 0x000A980C
		// (set) Token: 0x060034D5 RID: 13525 RVA: 0x000AB639 File Offset: 0x000A9839
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_AlternateText")]
		public virtual string AlternateText
		{
			get
			{
				object obj = base.ViewState["AlternateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["AlternateText"]))
				{
					base.ViewState["AlternateText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060034D6 RID: 13526 RVA: 0x000AB66C File Offset: 0x000A986C
		// (set) Token: 0x060034D7 RID: 13527 RVA: 0x00086A89 File Offset: 0x00084C89
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("ImageField_ConvertEmptyStringToNull")]
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				object obj = base.ViewState["ConvertEmptyStringToNull"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["ConvertEmptyStringToNull"] = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x060034D8 RID: 13528 RVA: 0x000AB698 File Offset: 0x000A9898
		// (set) Token: 0x060034D9 RID: 13529 RVA: 0x000AB6C5 File Offset: 0x000A98C5
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("ImageField_DataAlternateTextField")]
		public virtual string DataAlternateTextField
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataAlternateTextField"]))
				{
					base.ViewState["DataAlternateTextField"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x060034DA RID: 13530 RVA: 0x000AB6F8 File Offset: 0x000A98F8
		// (set) Token: 0x060034DB RID: 13531 RVA: 0x000AB725 File Offset: 0x000A9925
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_DataAlternateTextFormatString")]
		public virtual string DataAlternateTextFormatString
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataAlternateTextFormatString"]))
				{
					base.ViewState["DataAlternateTextFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x000AB758 File Offset: 0x000A9958
		// (set) Token: 0x060034DD RID: 13533 RVA: 0x000AB7A0 File Offset: 0x000A99A0
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("ImageField_ImageUrlField")]
		public virtual string DataImageUrlField
		{
			get
			{
				if (this._dataField == null)
				{
					object obj = base.ViewState["DataImageUrlField"];
					if (obj != null)
					{
						this._dataField = (string)obj;
					}
					else
					{
						this._dataField = string.Empty;
					}
				}
				return this._dataField;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataImageUrlField"]))
				{
					base.ViewState["DataImageUrlField"] = value;
					this._dataField = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x000AB7D8 File Offset: 0x000A99D8
		// (set) Token: 0x060034DF RID: 13535 RVA: 0x000AB805 File Offset: 0x000A9A05
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_ImageUrlFormatString")]
		public virtual string DataImageUrlFormatString
		{
			get
			{
				object obj = base.ViewState["DataImageUrlFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataImageUrlFormatString"]))
				{
					base.ViewState["DataImageUrlFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x060034E0 RID: 13536 RVA: 0x000AB838 File Offset: 0x000A9A38
		// (set) Token: 0x060034E1 RID: 13537 RVA: 0x00086D55 File Offset: 0x00084F55
		[Localizable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("BoundField_NullDisplayText")]
		public virtual string NullDisplayText
		{
			get
			{
				object obj = base.ViewState["NullDisplayText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NullDisplayText"]))
				{
					base.ViewState["NullDisplayText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x000AB868 File Offset: 0x000A9A68
		// (set) Token: 0x060034E3 RID: 13539 RVA: 0x000AB895 File Offset: 0x000A9A95
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("ImageField_NullImageUrl")]
		public virtual string NullImageUrl
		{
			get
			{
				object obj = base.ViewState["NullImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NullImageUrl"]))
				{
					base.ViewState["NullImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x060034E4 RID: 13540 RVA: 0x000AB8C8 File Offset: 0x000A9AC8
		// (set) Token: 0x060034E5 RID: 13541 RVA: 0x000AB8F4 File Offset: 0x000A9AF4
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("ImageField_ReadOnly")]
		public virtual bool ReadOnly
		{
			get
			{
				object obj = base.ViewState["ReadOnly"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ReadOnly"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ReadOnly"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x000AB93C File Offset: 0x000A9B3C
		protected override void CopyProperties(DataControlField newField)
		{
			((ImageField)newField).AlternateText = this.AlternateText;
			((ImageField)newField).ConvertEmptyStringToNull = this.ConvertEmptyStringToNull;
			((ImageField)newField).DataAlternateTextField = this.DataAlternateTextField;
			((ImageField)newField).DataAlternateTextFormatString = this.DataAlternateTextFormatString;
			((ImageField)newField).DataImageUrlField = this.DataImageUrlField;
			((ImageField)newField).DataImageUrlFormatString = this.DataImageUrlFormatString;
			((ImageField)newField).NullDisplayText = this.NullDisplayText;
			((ImageField)newField).NullImageUrl = this.NullImageUrl;
			((ImageField)newField).ReadOnly = this.ReadOnly;
			base.CopyProperties(newField);
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x000AB9E9 File Offset: 0x000A9BE9
		protected override DataControlField CreateField()
		{
			return new ImageField();
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x000AB9F0 File Offset: 0x000A9BF0
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			string dataImageUrlField = this.DataImageUrlField;
			object obj = null;
			bool flag = false;
			if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal && !this.InsertVisible)
			{
				return;
			}
			if (cell.Controls.Count == 0)
			{
				return;
			}
			Control control = cell.Controls[0];
			Image image = control as Image;
			if (image != null)
			{
				if (includeReadOnly)
				{
					flag = true;
					if (image.Visible)
					{
						obj = image.ImageUrl;
					}
				}
			}
			else
			{
				TextBox textBox = control as TextBox;
				if (textBox != null)
				{
					obj = textBox.Text;
					flag = true;
				}
			}
			if (obj != null || flag)
			{
				if (this.ConvertEmptyStringToNull && obj is string && ((string)obj).Length == 0)
				{
					obj = null;
				}
				if (dictionary.Contains(dataImageUrlField))
				{
					dictionary[dataImageUrlField] = obj;
					return;
				}
				dictionary.Add(dataImageUrlField, obj);
			}
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x000ABAB0 File Offset: 0x000A9CB0
		protected virtual string FormatImageUrlValue(object dataValue)
		{
			string result = string.Empty;
			string dataImageUrlFormatString = this.DataImageUrlFormatString;
			if (!DataBinder.IsNull(dataValue))
			{
				string text = dataValue.ToString();
				if (text.Length > 0)
				{
					if (dataImageUrlFormatString.Length == 0)
					{
						result = text;
					}
					else
					{
						result = string.Format(CultureInfo.CurrentCulture, dataImageUrlFormatString, new object[]
						{
							dataValue
						});
					}
				}
				return result;
			}
			return null;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x000ABB0C File Offset: 0x000A9D0C
		protected virtual string GetFormattedAlternateText(Control controlContainer)
		{
			string dataAlternateTextField = this.DataAlternateTextField;
			string dataAlternateTextFormatString = this.DataAlternateTextFormatString;
			string result;
			if (dataAlternateTextField.Length > 0)
			{
				object value = this.GetValue(controlContainer, dataAlternateTextField, ref this._altTextFieldDesc);
				string text = string.Empty;
				if (!DataBinder.IsNull(value))
				{
					text = value.ToString();
				}
				if (dataAlternateTextFormatString.Length > 0)
				{
					result = string.Format(CultureInfo.CurrentCulture, dataAlternateTextFormatString, new object[]
					{
						value
					});
				}
				else
				{
					result = text;
				}
			}
			else
			{
				result = this.AlternateText;
			}
			return result;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x00087091 File Offset: 0x00085291
		protected virtual string GetDesignTimeValue()
		{
			return SR.GetString("Sample_Databound_Text");
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x000ABB84 File Offset: 0x000A9D84
		protected virtual object GetValue(Control controlContainer, string fieldName, ref PropertyDescriptor cachedDescriptor)
		{
			object result = null;
			if (controlContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(controlContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (cachedDescriptor == null && !fieldName.Equals(ImageField.ThisExpression))
			{
				cachedDescriptor = TypeDescriptor.GetProperties(dataItem).Find(fieldName, true);
				if (cachedDescriptor == null && !base.DesignMode)
				{
					throw new HttpException(SR.GetString("Field_Not_Found", new object[]
					{
						fieldName
					}));
				}
			}
			if (cachedDescriptor != null && dataItem != null)
			{
				result = cachedDescriptor.GetValue(dataItem);
			}
			else if (!base.DesignMode)
			{
				result = dataItem;
			}
			return result;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x000ABC2D File Offset: 0x000A9E2D
		public override bool Initialize(bool enableSorting, Control control)
		{
			base.Initialize(enableSorting, control);
			this._imageFieldDesc = null;
			this._altTextFieldDesc = null;
			return false;
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000ABC47 File Offset: 0x000A9E47
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				this.InitializeDataCell(cell, rowState);
			}
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x000ABC60 File Offset: 0x000A9E60
		protected virtual void InitializeDataCell(DataControlFieldCell cell, DataControlRowState rowState)
		{
			Control control = null;
			if (((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && !this.ReadOnly) || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
			{
				TextBox textBox = new TextBox();
				cell.Controls.Add(textBox);
				if (this.DataImageUrlField.Length != 0 && (rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					control = textBox;
				}
			}
			else if (this.DataImageUrlField.Length != 0)
			{
				control = cell;
				Image child = new Image();
				Label child2 = new Label();
				cell.Controls.Add(child);
				cell.Controls.Add(child2);
			}
			if (control != null && base.Visible)
			{
				control.DataBinding += this.OnDataBindField;
			}
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x000ABCFC File Offset: 0x000A9EFC
		protected virtual void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			string nullImageUrl = this.NullImageUrl;
			string formattedAlternateText = this.GetFormattedAlternateText(namingContainer);
			if (base.DesignMode && control is TableCell)
			{
				if (control.Controls.Count == 0 || !(control.Controls[0] is Image))
				{
					throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[]
					{
						this.DataImageUrlField
					}));
				}
				((Image)control.Controls[0]).Visible = false;
				((TableCell)control).Text = this.GetDesignTimeValue();
				return;
			}
			else
			{
				object value = this.GetValue(namingContainer, this.DataImageUrlField, ref this._imageFieldDesc);
				string text = this.FormatImageUrlValue(value);
				if (control is TableCell)
				{
					TableCell tableCell = (TableCell)control;
					if (tableCell.Controls.Count < 2 || !(tableCell.Controls[0] is Image) || !(tableCell.Controls[1] is Label))
					{
						throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[]
						{
							this.DataImageUrlField
						}));
					}
					Image image = (Image)tableCell.Controls[0];
					Label label = (Label)tableCell.Controls[1];
					label.Visible = false;
					if (text == null || (this.ConvertEmptyStringToNull && text.Length == 0))
					{
						if (nullImageUrl.Length > 0)
						{
							text = nullImageUrl;
						}
						else
						{
							image.Visible = false;
							label.Text = this.NullDisplayText;
							label.Visible = true;
						}
					}
					if (!CrossSiteScriptingValidation.IsDangerousUrl(text))
					{
						image.ImageUrl = text;
					}
					image.AlternateText = formattedAlternateText;
					return;
				}
				else
				{
					if (!(control is TextBox))
					{
						throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[]
						{
							this.DataImageUrlField
						}));
					}
					((TextBox)control).Text = value.ToString();
					((TextBox)control).ToolTip = formattedAlternateText;
					if (value != null && value.GetType().IsPrimitive)
					{
						((TextBox)control).Columns = 5;
					}
					return;
				}
			}
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x040021AE RID: 8622
		public static readonly string ThisExpression = "!";

		// Token: 0x040021AF RID: 8623
		private PropertyDescriptor _imageFieldDesc;

		// Token: 0x040021B0 RID: 8624
		private PropertyDescriptor _altTextFieldDesc;

		// Token: 0x040021B1 RID: 8625
		private string _dataField;
	}
}
