using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000389 RID: 905
	public class ButtonField : ButtonFieldBase
	{
		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x000884A8 File Offset: 0x000866A8
		// (set) Token: 0x06002A25 RID: 10789 RVA: 0x000884D5 File Offset: 0x000866D5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("WebControl_CommandName")]
		public virtual string CommandName
		{
			get
			{
				object obj = base.ViewState["CommandName"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["CommandName"]))
				{
					base.ViewState["CommandName"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x00088508 File Offset: 0x00086708
		// (set) Token: 0x06002A27 RID: 10791 RVA: 0x00088535 File Offset: 0x00086735
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_DataTextField")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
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

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x00088568 File Offset: 0x00086768
		// (set) Token: 0x06002A29 RID: 10793 RVA: 0x00088595 File Offset: 0x00086795
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_DataTextFormatString")]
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

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x000885C8 File Offset: 0x000867C8
		// (set) Token: 0x06002A2B RID: 10795 RVA: 0x000885F5 File Offset: 0x000867F5
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("ButtonField_ImageUrl")]
		[UrlProperty]
		public virtual string ImageUrl
		{
			get
			{
				object obj = base.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["ImageUrl"]))
				{
					base.ViewState["ImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002A2C RID: 10796 RVA: 0x00088628 File Offset: 0x00086828
		// (set) Token: 0x06002A2D RID: 10797 RVA: 0x00088655 File Offset: 0x00086855
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_Text")]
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

		// Token: 0x06002A2E RID: 10798 RVA: 0x00088688 File Offset: 0x00086888
		protected override void CopyProperties(DataControlField newField)
		{
			((ButtonField)newField).CommandName = this.CommandName;
			((ButtonField)newField).DataTextField = this.DataTextField;
			((ButtonField)newField).DataTextFormatString = this.DataTextFormatString;
			((ButtonField)newField).ImageUrl = this.ImageUrl;
			((ButtonField)newField).Text = this.Text;
			base.CopyProperties(newField);
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000886F1 File Offset: 0x000868F1
		protected override DataControlField CreateField()
		{
			return new ButtonField();
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x000886F8 File Offset: 0x000868F8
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

		// Token: 0x06002A31 RID: 10801 RVA: 0x00088742 File Offset: 0x00086942
		public override bool Initialize(bool sortingEnabled, Control control)
		{
			base.Initialize(sortingEnabled, control);
			this.textFieldDesc = null;
			return false;
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x00088758 File Offset: 0x00086958
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType != DataControlCellType.Header && cellType != DataControlCellType.Footer)
			{
				IPostBackContainer postBackContainer = base.Control as IPostBackContainer;
				bool causesValidation = this.CausesValidation;
				bool flag = true;
				IButtonControl buttonControl;
				switch (this.ButtonType)
				{
				case ButtonType.Button:
					if (postBackContainer != null && !causesValidation)
					{
						buttonControl = new DataControlButton(postBackContainer);
						flag = false;
						goto IL_A5;
					}
					buttonControl = new Button();
					goto IL_A5;
				case ButtonType.Link:
					if (postBackContainer != null && !causesValidation)
					{
						buttonControl = new DataControlLinkButton(postBackContainer);
						flag = false;
						goto IL_A5;
					}
					buttonControl = new DataControlLinkButton(null);
					goto IL_A5;
				}
				if (postBackContainer != null && !causesValidation)
				{
					buttonControl = new DataControlImageButton(postBackContainer);
					flag = false;
				}
				else
				{
					buttonControl = new ImageButton();
				}
				((ImageButton)buttonControl).ImageUrl = this.ImageUrl;
				IL_A5:
				buttonControl.Text = this.Text;
				buttonControl.CommandName = this.CommandName;
				buttonControl.CommandArgument = rowIndex.ToString(CultureInfo.InvariantCulture);
				if (flag)
				{
					buttonControl.CausesValidation = causesValidation;
				}
				buttonControl.ValidationGroup = this.ValidationGroup;
				if (this.DataTextField.Length != 0 && base.Visible)
				{
					((WebControl)buttonControl).DataBinding += this.OnDataBindField;
				}
				cell.Controls.Add((WebControl)buttonControl);
			}
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x00088888 File Offset: 0x00086A88
		private void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			if (namingContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(namingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (this.textFieldDesc == null && dataItem != null)
			{
				string dataTextField = this.DataTextField;
				this.textFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(dataTextField, true);
				if (this.textFieldDesc == null && !base.DesignMode)
				{
					throw new HttpException(SR.GetString("Field_Not_Found", new object[]
					{
						dataTextField
					}));
				}
			}
			string text;
			if (this.textFieldDesc != null && dataItem != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text = this.FormatDataTextValue(value);
			}
			else
			{
				text = SR.GetString("Sample_Databound_Text");
			}
			((IButtonControl)control).Text = text;
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04001E96 RID: 7830
		private PropertyDescriptor textFieldDesc;
	}
}
