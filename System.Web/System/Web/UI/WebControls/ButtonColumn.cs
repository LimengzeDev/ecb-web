using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000387 RID: 903
	public class ButtonColumn : DataGridColumn
	{
		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06002A11 RID: 10769 RVA: 0x000880A8 File Offset: 0x000862A8
		// (set) Token: 0x06002A12 RID: 10770 RVA: 0x000880D1 File Offset: 0x000862D1
		[WebCategory("Appearance")]
		[DefaultValue(ButtonColumnType.LinkButton)]
		[WebSysDescription("ButtonColumn_ButtonType")]
		public virtual ButtonColumnType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonColumnType)obj;
				}
				return ButtonColumnType.LinkButton;
			}
			set
			{
				if (value < ButtonColumnType.LinkButton || value > ButtonColumnType.PushButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ButtonType"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06002A13 RID: 10771 RVA: 0x00088104 File Offset: 0x00086304
		// (set) Token: 0x06002A14 RID: 10772 RVA: 0x0008812D File Offset: 0x0008632D
		[DefaultValue(false)]
		[WebSysDescription("ButtonColumn_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["CausesValidation"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06002A15 RID: 10773 RVA: 0x0008814C File Offset: 0x0008634C
		// (set) Token: 0x06002A16 RID: 10774 RVA: 0x00088179 File Offset: 0x00086379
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
				base.ViewState["CommandName"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x00088194 File Offset: 0x00086394
		// (set) Token: 0x06002A18 RID: 10776 RVA: 0x000881C1 File Offset: 0x000863C1
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_DataTextField")]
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

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002A19 RID: 10777 RVA: 0x000881DC File Offset: 0x000863DC
		// (set) Token: 0x06002A1A RID: 10778 RVA: 0x00088209 File Offset: 0x00086409
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_DataTextFormatString")]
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

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x00088224 File Offset: 0x00086424
		// (set) Token: 0x06002A1C RID: 10780 RVA: 0x00088251 File Offset: 0x00086451
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_Text")]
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

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002A1D RID: 10781 RVA: 0x0008826C File Offset: 0x0008646C
		// (set) Token: 0x06002A1E RID: 10782 RVA: 0x00088299 File Offset: 0x00086499
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = base.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ValidationGroup"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x000882B4 File Offset: 0x000864B4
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

		// Token: 0x06002A20 RID: 10784 RVA: 0x000882FE File Offset: 0x000864FE
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x00088310 File Offset: 0x00086510
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				WebControl webControl;
				if (this.ButtonType == ButtonColumnType.LinkButton)
				{
					webControl = new DataGridLinkButton
					{
						Text = this.Text,
						CommandName = this.CommandName,
						CausesValidation = this.CausesValidation,
						ValidationGroup = this.ValidationGroup
					};
				}
				else
				{
					webControl = new Button
					{
						Text = this.Text,
						CommandName = this.CommandName,
						CausesValidation = this.CausesValidation,
						ValidationGroup = this.ValidationGroup
					};
				}
				if (this.DataTextField.Length != 0)
				{
					webControl.DataBinding += this.OnDataBindColumn;
				}
				cell.Controls.Add(webControl);
			}
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000883DC File Offset: 0x000865DC
		private void OnDataBindColumn(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			DataGridItem dataGridItem = (DataGridItem)control.NamingContainer;
			object dataItem = dataGridItem.DataItem;
			if (this.textFieldDesc == null)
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
			if (this.textFieldDesc != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text = this.FormatDataTextValue(value);
			}
			else
			{
				text = SR.GetString("Sample_Databound_Text");
			}
			if (control is LinkButton)
			{
				((LinkButton)control).Text = text;
				return;
			}
			((Button)control).Text = text;
		}

		// Token: 0x04001E92 RID: 7826
		private PropertyDescriptor textFieldDesc;
	}
}
