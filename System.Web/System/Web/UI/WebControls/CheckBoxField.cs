using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000391 RID: 913
	public class CheckBoxField : BoundField
	{
		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x0008E03E File Offset: 0x0008C23E
		// (set) Token: 0x06002B73 RID: 11123 RVA: 0x0008E067 File Offset: 0x0008C267
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool ApplyFormatInEditMode
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"ApplyFormatInEditMode"
					}));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"ApplyFormatInEditMode"
					}));
				}
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x0008E08F File Offset: 0x0008C28F
		// (set) Token: 0x06002B75 RID: 11125 RVA: 0x0008E097 File Offset: 0x0008C297
		[TypeConverter("System.Web.UI.Design.DataSourceBooleanViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public override string DataField
		{
			get
			{
				return base.DataField;
			}
			set
			{
				base.DataField = value;
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002B76 RID: 11126 RVA: 0x0008E0A0 File Offset: 0x0008C2A0
		// (set) Token: 0x06002B77 RID: 11127 RVA: 0x0008E0CD File Offset: 0x0008C2CD
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string DataFormatString
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"DataFormatString"
					}));
				}
				return string.Empty;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"DataFormatString"
					}));
				}
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06002B78 RID: 11128 RVA: 0x0008E0F5 File Offset: 0x0008C2F5
		// (set) Token: 0x06002B79 RID: 11129 RVA: 0x0008E11E File Offset: 0x0008C31E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HtmlEncode
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"HtmlEncode"
					}));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"HtmlEncode"
					}));
				}
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06002B7A RID: 11130 RVA: 0x0008E146 File Offset: 0x0008C346
		// (set) Token: 0x06002B7B RID: 11131 RVA: 0x0008E16F File Offset: 0x0008C36F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HtmlEncodeFormatString
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"HtmlEncodeFormatString"
					}));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"HtmlEncodeFormatString"
					}));
				}
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x0008E197 File Offset: 0x0008C397
		// (set) Token: 0x06002B7D RID: 11133 RVA: 0x0008E1C4 File Offset: 0x0008C3C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string NullDisplayText
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"NullDisplayText"
					}));
				}
				return string.Empty;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"NullDisplayText"
					}));
				}
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool SupportsHtmlEncode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002B7F RID: 11135 RVA: 0x0008E1EC File Offset: 0x0008C3EC
		// (set) Token: 0x06002B80 RID: 11136 RVA: 0x00088655 File Offset: 0x00086855
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("CheckBoxField_Text")]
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

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x0008E219 File Offset: 0x0008C419
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x0008E242 File Offset: 0x0008C442
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool ConvertEmptyStringToNull
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"ConvertEmptyStringToNull"
					}));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[]
					{
						"ConvertEmptyStringToNull"
					}));
				}
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x0008E26A File Offset: 0x0008C46A
		protected override void CopyProperties(DataControlField newField)
		{
			((CheckBoxField)newField).Text = this.Text;
			this._suppressPropertyThrows = true;
			((CheckBoxField)newField)._suppressPropertyThrows = true;
			base.CopyProperties(newField);
			this._suppressPropertyThrows = false;
			((CheckBoxField)newField)._suppressPropertyThrows = false;
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x0008E2AA File Offset: 0x0008C4AA
		protected override DataControlField CreateField()
		{
			return new CheckBoxField();
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x0008E2B4 File Offset: 0x0008C4B4
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			string dataField = this.DataField;
			object obj = null;
			if (cell.Controls.Count > 0)
			{
				Control control = cell.Controls[0];
				CheckBox checkBox = control as CheckBox;
				if (checkBox != null && (includeReadOnly || checkBox.Enabled))
				{
					obj = checkBox.Checked;
				}
			}
			if (obj != null)
			{
				if (dictionary.Contains(dataField))
				{
					dictionary[dataField] = obj;
					return;
				}
				dictionary.Add(dataField, obj);
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x0008E326 File Offset: 0x0008C526
		protected override object GetDesignTimeValue()
		{
			return true;
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x0008E330 File Offset: 0x0008C530
		protected override void InitializeDataCell(DataControlFieldCell cell, DataControlRowState rowState)
		{
			CheckBox checkBox = null;
			CheckBox checkBox2 = null;
			if (((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && !this.ReadOnly) || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
			{
				CheckBox checkBox3 = new CheckBox();
				checkBox3.ToolTip = this.HeaderText;
				checkBox = checkBox3;
				if (this.DataField.Length != 0 && (rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					checkBox2 = checkBox3;
				}
			}
			else if (this.DataField.Length != 0)
			{
				CheckBox checkBox4 = new CheckBox();
				checkBox4.Text = this.Text;
				checkBox4.Enabled = false;
				checkBox = checkBox4;
				checkBox2 = checkBox4;
			}
			if (checkBox != null)
			{
				cell.Controls.Add(checkBox);
			}
			if (checkBox2 != null && base.Visible)
			{
				checkBox2.DataBinding += this.OnDataBindField;
			}
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x0008E3D4 File Offset: 0x0008C5D4
		protected override void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			object value = this.GetValue(namingContainer);
			if (!(control is CheckBox))
			{
				throw new HttpException(SR.GetString("CheckBoxField_WrongControlType", new object[]
				{
					this.DataField
				}));
			}
			if (DataBinder.IsNull(value))
			{
				((CheckBox)control).Checked = false;
			}
			else if (value is bool)
			{
				((CheckBox)control).Checked = (bool)value;
			}
			else
			{
				try
				{
					((CheckBox)control).Checked = bool.Parse(value.ToString());
				}
				catch (FormatException innerException)
				{
					throw new HttpException(SR.GetString("CheckBoxField_CouldntParseAsBoolean", new object[]
					{
						this.DataField
					}), innerException);
				}
			}
			((CheckBox)control).Text = this.Text;
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04001F14 RID: 7956
		private bool _suppressPropertyThrows;
	}
}
