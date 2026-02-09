using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F3 RID: 1267
	public class TemplateField : DataControlField
	{
		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x000CAAD3 File Offset: 0x000C8CD3
		// (set) Token: 0x06003F1C RID: 16156 RVA: 0x000CAADB File Offset: 0x000C8CDB
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_AlternatingItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate AlternatingItemTemplate
		{
			get
			{
				return this.alternatingItemTemplate;
			}
			set
			{
				this.alternatingItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06003F1D RID: 16157 RVA: 0x00086A08 File Offset: 0x00084C08
		// (set) Token: 0x06003F1E RID: 16158 RVA: 0x00086A10 File Offset: 0x00084C10
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ValidateRequestMode")]
		[DefaultValue(ValidateRequestMode.Inherit)]
		public new ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return base.ValidateRequestMode;
			}
			set
			{
				base.ValidateRequestMode = value;
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06003F1F RID: 16159 RVA: 0x000CAAEC File Offset: 0x000C8CEC
		// (set) Token: 0x06003F20 RID: 16160 RVA: 0x00086A89 File Offset: 0x00084C89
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

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x000CAB15 File Offset: 0x000C8D15
		// (set) Token: 0x06003F22 RID: 16162 RVA: 0x000CAB1D File Offset: 0x000C8D1D
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_EditItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this.editItemTemplate;
			}
			set
			{
				this.editItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06003F23 RID: 16163 RVA: 0x000CAB2C File Offset: 0x000C8D2C
		// (set) Token: 0x06003F24 RID: 16164 RVA: 0x000CAB34 File Offset: 0x000C8D34
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_FooterTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer))]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this.footerTemplate;
			}
			set
			{
				this.footerTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06003F25 RID: 16165 RVA: 0x000CAB43 File Offset: 0x000C8D43
		// (set) Token: 0x06003F26 RID: 16166 RVA: 0x000CAB4B File Offset: 0x000C8D4B
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_HeaderTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer))]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this.headerTemplate;
			}
			set
			{
				this.headerTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06003F27 RID: 16167 RVA: 0x000CAB5A File Offset: 0x000C8D5A
		// (set) Token: 0x06003F28 RID: 16168 RVA: 0x000CAB62 File Offset: 0x000C8D62
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_InsertItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate InsertItemTemplate
		{
			get
			{
				return this.insertItemTemplate;
			}
			set
			{
				this.insertItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06003F29 RID: 16169 RVA: 0x000CAB71 File Offset: 0x000C8D71
		// (set) Token: 0x06003F2A RID: 16170 RVA: 0x000CAB79 File Offset: 0x000C8D79
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_ItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.itemTemplate;
			}
			set
			{
				this.itemTemplate = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x000CAB88 File Offset: 0x000C8D88
		protected override void CopyProperties(DataControlField newField)
		{
			((TemplateField)newField).ConvertEmptyStringToNull = this.ConvertEmptyStringToNull;
			((TemplateField)newField).AlternatingItemTemplate = this.AlternatingItemTemplate;
			((TemplateField)newField).ItemTemplate = this.ItemTemplate;
			((TemplateField)newField).FooterTemplate = this.FooterTemplate;
			((TemplateField)newField).EditItemTemplate = this.EditItemTemplate;
			((TemplateField)newField).HeaderTemplate = this.HeaderTemplate;
			((TemplateField)newField).InsertItemTemplate = this.InsertItemTemplate;
			base.CopyProperties(newField);
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x000CAC13 File Offset: 0x000C8E13
		protected override DataControlField CreateField()
		{
			return new TemplateField();
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x000CAC1C File Offset: 0x000C8E1C
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			DataBoundControlHelper.ExtractValuesFromBindableControls(dictionary, cell);
			IBindableTemplate bindableTemplate = this.ItemTemplate as IBindableTemplate;
			if ((rowState & DataControlRowState.Alternate) != DataControlRowState.Normal && this.AlternatingItemTemplate != null)
			{
				bindableTemplate = (this.AlternatingItemTemplate as IBindableTemplate);
			}
			if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && this.EditItemTemplate != null)
			{
				bindableTemplate = (this.EditItemTemplate as IBindableTemplate);
			}
			else if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal && this.InsertVisible)
			{
				if (this.InsertItemTemplate != null)
				{
					bindableTemplate = (this.InsertItemTemplate as IBindableTemplate);
				}
				else if (this.EditItemTemplate != null)
				{
					bindableTemplate = (this.EditItemTemplate as IBindableTemplate);
				}
			}
			if (bindableTemplate != null)
			{
				bool convertEmptyStringToNull = this.ConvertEmptyStringToNull;
				foreach (object obj in bindableTemplate.ExtractValues(cell.BindingContainer))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (convertEmptyStringToNull && value is string && ((string)value).Length == 0)
					{
						dictionary[dictionaryEntry.Key] = null;
					}
					else
					{
						dictionary[dictionaryEntry.Key] = value;
					}
				}
			}
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x000CAD44 File Offset: 0x000C8F44
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			ITemplate template = null;
			switch (cellType)
			{
			case DataControlCellType.Header:
				template = this.headerTemplate;
				break;
			case DataControlCellType.Footer:
				template = this.footerTemplate;
				break;
			case DataControlCellType.DataCell:
				template = this.itemTemplate;
				if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					if (this.editItemTemplate != null)
					{
						template = this.editItemTemplate;
					}
				}
				else if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
				{
					if (this.insertItemTemplate != null)
					{
						template = this.insertItemTemplate;
					}
					else if (this.editItemTemplate != null)
					{
						template = this.editItemTemplate;
					}
				}
				else if ((rowState & DataControlRowState.Alternate) != DataControlRowState.Normal && this.alternatingItemTemplate != null)
				{
					template = this.alternatingItemTemplate;
				}
				break;
			}
			if (template != null)
			{
				cell.Text = string.Empty;
				template.InstantiateIn(cell);
				return;
			}
			if (cellType == DataControlCellType.DataCell)
			{
				cell.Text = "&nbsp;";
			}
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x000CAE01 File Offset: 0x000C9001
		public override void ValidateSupportsCallback()
		{
			throw new NotSupportedException(SR.GetString("TemplateField_CallbacksNotSupported", new object[]
			{
				base.Control.ID
			}));
		}

		// Token: 0x0400242D RID: 9261
		private ITemplate headerTemplate;

		// Token: 0x0400242E RID: 9262
		private ITemplate footerTemplate;

		// Token: 0x0400242F RID: 9263
		private ITemplate itemTemplate;

		// Token: 0x04002430 RID: 9264
		private ITemplate editItemTemplate;

		// Token: 0x04002431 RID: 9265
		private ITemplate alternatingItemTemplate;

		// Token: 0x04002432 RID: 9266
		private ITemplate insertItemTemplate;
	}
}
