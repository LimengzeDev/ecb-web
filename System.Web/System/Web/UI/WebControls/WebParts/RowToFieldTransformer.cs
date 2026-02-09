using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000568 RID: 1384
	[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartField))]
	public sealed class RowToFieldTransformer : WebPartTransformer, IWebPartField
	{
		// Token: 0x0600463F RID: 17983 RVA: 0x000E7628 File Offset: 0x000E5828
		public override Control CreateConfigurationControl()
		{
			return new RowToFieldTransformer.RowToFieldConfigurationWizard(this);
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06004640 RID: 17984 RVA: 0x000E7630 File Offset: 0x000E5830
		// (set) Token: 0x06004641 RID: 17985 RVA: 0x000E7646 File Offset: 0x000E5846
		public string FieldName
		{
			get
			{
				if (this._fieldName == null)
				{
					return string.Empty;
				}
				return this._fieldName;
			}
			set
			{
				this._fieldName = value;
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06004642 RID: 17986 RVA: 0x000E764F File Offset: 0x000E584F
		private PropertyDescriptorCollection ProviderSchema
		{
			get
			{
				if (this._provider == null)
				{
					return null;
				}
				return this._provider.Schema;
			}
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x000E7668 File Offset: 0x000E5868
		private void GetRowData(object rowData)
		{
			object fieldValue = null;
			if (rowData != null)
			{
				PropertyDescriptor schema = ((IWebPartField)this).Schema;
				if (schema != null)
				{
					fieldValue = schema.GetValue(rowData);
				}
			}
			this._callback(fieldValue);
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x000E7698 File Offset: 0x000E5898
		protected internal override void LoadConfigurationState(object savedState)
		{
			this._fieldName = (string)savedState;
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x000E76A6 File Offset: 0x000E58A6
		protected internal override object SaveConfigurationState()
		{
			return this._fieldName;
		}

		// Token: 0x06004646 RID: 17990 RVA: 0x000E76AE File Offset: 0x000E58AE
		public override object Transform(object providerData)
		{
			this._provider = (IWebPartRow)providerData;
			return this;
		}

		// Token: 0x06004647 RID: 17991 RVA: 0x000E76BD File Offset: 0x000E58BD
		void IWebPartField.GetFieldValue(FieldCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (this._provider != null)
			{
				this._callback = callback;
				this._provider.GetRowData(new RowCallback(this.GetRowData));
				return;
			}
			callback(null);
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06004648 RID: 17992 RVA: 0x000E76FC File Offset: 0x000E58FC
		PropertyDescriptor IWebPartField.Schema
		{
			get
			{
				PropertyDescriptorCollection providerSchema = this.ProviderSchema;
				if (providerSchema == null)
				{
					return null;
				}
				return providerSchema.Find(this.FieldName, true);
			}
		}

		// Token: 0x04002692 RID: 9874
		private IWebPartRow _provider;

		// Token: 0x04002693 RID: 9875
		private string _fieldName;

		// Token: 0x04002694 RID: 9876
		private FieldCallback _callback;

		// Token: 0x020009F2 RID: 2546
		private sealed class RowToFieldConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x06006D27 RID: 27943 RVA: 0x0018665D File Offset: 0x0018485D
			public RowToFieldConfigurationWizard(RowToFieldTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001E0A RID: 7690
			// (get) Token: 0x06006D28 RID: 27944 RVA: 0x00002AA3 File Offset: 0x00000CA3
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17001E0B RID: 7691
			// (get) Token: 0x06006D29 RID: 27945 RVA: 0x0018666C File Offset: 0x0018486C
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x06006D2A RID: 27946 RVA: 0x0018667C File Offset: 0x0018487C
			protected override void CreateWizardSteps()
			{
				WizardStep wizardStep = new WizardStep();
				this._fieldName = new DropDownList();
				this._fieldName.ID = "FieldName";
				if (base.OldProviderNames != null)
				{
					for (int i = 0; i < base.OldProviderNames.Length / 2; i++)
					{
						ListItem listItem = new ListItem(base.OldProviderNames[2 * i], base.OldProviderNames[2 * i + 1]);
						if (string.Equals(listItem.Value, this._owner.FieldName, StringComparison.OrdinalIgnoreCase))
						{
							listItem.Selected = true;
						}
						this._fieldName.Items.Add(listItem);
					}
				}
				else
				{
					this._fieldName.Items.Add(new ListItem(SR.GetString("RowToFieldTransformer_NoProviderSchema")));
					this._fieldName.Enabled = false;
				}
				Label label = new Label();
				label.Text = SR.GetString("RowToFieldTransformer_FieldName");
				label.AssociatedControlID = this._fieldName.ID;
				wizardStep.Controls.Add(label);
				wizardStep.Controls.Add(new LiteralControl(" "));
				wizardStep.Controls.Add(this._fieldName);
				this.WizardSteps.Add(wizardStep);
			}

			// Token: 0x06006D2B RID: 27947 RVA: 0x001867A8 File Offset: 0x001849A8
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				string fieldName = null;
				if (this._fieldName.Enabled)
				{
					fieldName = this._fieldName.SelectedValue;
				}
				this._owner.FieldName = fieldName;
				base.OnFinishButtonClick(e);
			}

			// Token: 0x04003A23 RID: 14883
			private DropDownList _fieldName;

			// Token: 0x04003A24 RID: 14884
			private RowToFieldTransformer _owner;

			// Token: 0x04003A25 RID: 14885
			private const string fieldNameID = "FieldName";
		}
	}
}
