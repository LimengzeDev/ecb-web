using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000569 RID: 1385
	[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartParameters))]
	public sealed class RowToParametersTransformer : WebPartTransformer, IWebPartParameters
	{
		// Token: 0x0600464A RID: 17994 RVA: 0x000E772A File Offset: 0x000E592A
		public override Control CreateConfigurationControl()
		{
			return new RowToParametersTransformer.RowToParametersConfigurationWizard(this);
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x000E7732 File Offset: 0x000E5932
		// (set) Token: 0x0600464C RID: 17996 RVA: 0x000E7753 File Offset: 0x000E5953
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ConsumerFieldNames
		{
			get
			{
				if (this._consumerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._consumerFieldNames.Clone();
			}
			set
			{
				this._consumerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x0600464D RID: 17997 RVA: 0x000E776C File Offset: 0x000E596C
		private PropertyDescriptorCollection ConsumerSchema
		{
			get
			{
				return this._consumerSchema;
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x0600464E RID: 17998 RVA: 0x000E7774 File Offset: 0x000E5974
		// (set) Token: 0x0600464F RID: 17999 RVA: 0x000E7795 File Offset: 0x000E5995
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ProviderFieldNames
		{
			get
			{
				if (this._providerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._providerFieldNames.Clone();
			}
			set
			{
				this._providerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06004650 RID: 18000 RVA: 0x000E77AE File Offset: 0x000E59AE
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

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06004651 RID: 18001 RVA: 0x000E77C8 File Offset: 0x000E59C8
		private PropertyDescriptorCollection SelectedProviderSchema
		{
			get
			{
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				PropertyDescriptorCollection providerSchema = this.ProviderSchema;
				if (providerSchema != null && this._providerFieldNames != null && this._providerFieldNames.Length != 0)
				{
					foreach (string name in this._providerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = providerSchema.Find(name, true);
						if (propertyDescriptor == null)
						{
							return new PropertyDescriptorCollection(null);
						}
						propertyDescriptorCollection.Add(propertyDescriptor);
					}
				}
				return propertyDescriptorCollection;
			}
		}

		// Token: 0x06004652 RID: 18002 RVA: 0x000E7834 File Offset: 0x000E5A34
		private void CheckFieldNamesLength()
		{
			int num = (this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0;
			int num2 = (this._providerFieldNames != null) ? this._providerFieldNames.Length : 0;
			if (num != num2)
			{
				throw new InvalidOperationException(SR.GetString("RowToParametersTransformer_DifferentFieldNamesLength"));
			}
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x000E7880 File Offset: 0x000E5A80
		private void GetRowData(object rowData)
		{
			IDictionary dictionary = null;
			if (rowData != null)
			{
				PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
				dictionary = new HybridDictionary(schema.Count);
				if (schema.Count > 0)
				{
					PropertyDescriptorCollection selectedProviderSchema = this.SelectedProviderSchema;
					if (selectedProviderSchema != null && selectedProviderSchema.Count > 0 && selectedProviderSchema.Count == schema.Count)
					{
						for (int i = 0; i < selectedProviderSchema.Count; i++)
						{
							PropertyDescriptor propertyDescriptor = selectedProviderSchema[i];
							PropertyDescriptor propertyDescriptor2 = schema[i];
							dictionary[propertyDescriptor2.Name] = propertyDescriptor.GetValue(rowData);
						}
					}
				}
			}
			this._callback(dictionary);
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x000E7914 File Offset: 0x000E5B14
		protected internal override void LoadConfigurationState(object savedState)
		{
			if (savedState != null)
			{
				string[] array = (string[])savedState;
				int num = array.Length;
				if (num % 2 != 0)
				{
					throw new InvalidOperationException(SR.GetString("RowToParametersTransformer_DifferentFieldNamesLength"));
				}
				int num2 = num / 2;
				this._consumerFieldNames = new string[num2];
				this._providerFieldNames = new string[num2];
				for (int i = 0; i < num2; i++)
				{
					this._consumerFieldNames[i] = array[2 * i];
					this._providerFieldNames[i] = array[2 * i + 1];
				}
			}
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x000E7988 File Offset: 0x000E5B88
		protected internal override object SaveConfigurationState()
		{
			this.CheckFieldNamesLength();
			int num = (this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0;
			if (num > 0)
			{
				string[] array = new string[num * 2];
				for (int i = 0; i < num; i++)
				{
					array[2 * i] = this._consumerFieldNames[i];
					array[2 * i + 1] = this._providerFieldNames[i];
				}
				return array;
			}
			return null;
		}

		// Token: 0x06004656 RID: 18006 RVA: 0x000E79E7 File Offset: 0x000E5BE7
		public override object Transform(object providerData)
		{
			this._provider = (IWebPartRow)providerData;
			return this;
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x000E79F8 File Offset: 0x000E5BF8
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this.CheckFieldNamesLength();
			if (this._provider != null)
			{
				this._callback = callback;
				this._provider.GetRowData(new RowCallback(this.GetRowData));
				return;
			}
			callback(null);
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06004658 RID: 18008 RVA: 0x000E7A48 File Offset: 0x000E5C48
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				this.CheckFieldNamesLength();
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				if (this._consumerSchema != null && this._consumerFieldNames != null && this._consumerFieldNames.Length != 0)
				{
					foreach (string name in this._consumerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = this._consumerSchema.Find(name, true);
						if (propertyDescriptor == null)
						{
							return new PropertyDescriptorCollection(null);
						}
						propertyDescriptorCollection.Add(propertyDescriptor);
					}
				}
				return propertyDescriptorCollection;
			}
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x000E7AB8 File Offset: 0x000E5CB8
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this._consumerSchema = schema;
		}

		// Token: 0x04002695 RID: 9877
		private IWebPartRow _provider;

		// Token: 0x04002696 RID: 9878
		private string[] _consumerFieldNames;

		// Token: 0x04002697 RID: 9879
		private string[] _providerFieldNames;

		// Token: 0x04002698 RID: 9880
		private PropertyDescriptorCollection _consumerSchema;

		// Token: 0x04002699 RID: 9881
		private ParametersCallback _callback;

		// Token: 0x020009F3 RID: 2547
		private sealed class RowToParametersConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x06006D2C RID: 27948 RVA: 0x001867E3 File Offset: 0x001849E3
			public RowToParametersConfigurationWizard(RowToParametersTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001E0C RID: 7692
			// (get) Token: 0x06006D2D RID: 27949 RVA: 0x001867F2 File Offset: 0x001849F2
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return this._owner.ConsumerSchema;
				}
			}

			// Token: 0x17001E0D RID: 7693
			// (get) Token: 0x06006D2E RID: 27950 RVA: 0x001867FF File Offset: 0x001849FF
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x06006D2F RID: 27951 RVA: 0x0018680C File Offset: 0x00184A0C
			protected override void CreateWizardSteps()
			{
				int num = (base.OldProviderNames != null) ? base.OldProviderNames.Length : 0;
				if (num > 0)
				{
					this._consumerFieldNames = new DropDownList[num / 2];
					ListItem[] array = null;
					int num2 = (base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0;
					if (num2 > 0)
					{
						array = new ListItem[num2 / 2];
						for (int i = 0; i < num2 / 2; i++)
						{
							array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
						}
					}
					for (int j = 0; j < num / 2; j++)
					{
						WizardStep wizardStep = new WizardStep();
						wizardStep.Controls.Add(new LiteralControl(SR.GetString("RowToParametersTransformer_ProviderFieldName") + " "));
						Label label = new Label();
						label.Text = HttpUtility.HtmlEncode(base.OldProviderNames[2 * j]);
						label.Font.Bold = true;
						wizardStep.Controls.Add(label);
						wizardStep.Controls.Add(new LiteralControl("<br />"));
						DropDownList dropDownList = new DropDownList();
						dropDownList.ID = "ConsumerFieldName" + j;
						if (array != null)
						{
							dropDownList.Items.Add(new ListItem());
							string[] providerFieldNames = this._owner._providerFieldNames;
							string[] consumerFieldNames = this._owner._consumerFieldNames;
							string b = base.OldProviderNames[2 * j + 1];
							string b2 = null;
							if (providerFieldNames != null)
							{
								for (int k = 0; k < providerFieldNames.Length; k++)
								{
									if (string.Equals(providerFieldNames[k], b, StringComparison.OrdinalIgnoreCase) && consumerFieldNames != null && consumerFieldNames.Length > k)
									{
										b2 = consumerFieldNames[k];
										break;
									}
								}
							}
							foreach (ListItem listItem in array)
							{
								ListItem listItem2 = new ListItem(listItem.Text, listItem.Value);
								if (string.Equals(listItem2.Value, b2, StringComparison.OrdinalIgnoreCase))
								{
									listItem2.Selected = true;
								}
								dropDownList.Items.Add(listItem2);
							}
						}
						else
						{
							dropDownList.Items.Add(new ListItem(SR.GetString("RowToParametersTransformer_NoConsumerSchema")));
							dropDownList.Enabled = false;
						}
						this._consumerFieldNames[j] = dropDownList;
						Label label2 = new Label();
						label2.Text = SR.GetString("RowToParametersTransformer_ConsumerFieldName");
						label2.AssociatedControlID = dropDownList.ID;
						wizardStep.Controls.Add(label2);
						wizardStep.Controls.Add(new LiteralControl(" "));
						wizardStep.Controls.Add(dropDownList);
						this.WizardSteps.Add(wizardStep);
					}
					return;
				}
				WizardStep wizardStep2 = new WizardStep();
				wizardStep2.Controls.Add(new LiteralControl(SR.GetString("RowToParametersTransformer_NoProviderSchema")));
				this.WizardSteps.Add(wizardStep2);
			}

			// Token: 0x06006D30 RID: 27952 RVA: 0x00186AE0 File Offset: 0x00184CE0
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = (base.OldProviderNames != null) ? base.OldProviderNames.Length : 0;
				if (num > 0)
				{
					for (int i = 0; i < this._consumerFieldNames.Length; i++)
					{
						DropDownList dropDownList = this._consumerFieldNames[i];
						if (dropDownList.Enabled)
						{
							string selectedValue = dropDownList.SelectedValue;
							if (!string.IsNullOrEmpty(selectedValue))
							{
								arrayList.Add(base.OldProviderNames[2 * i + 1]);
								arrayList2.Add(selectedValue);
							}
						}
					}
				}
				this._owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
				this._owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
				base.OnFinishButtonClick(e);
			}

			// Token: 0x04003A26 RID: 14886
			private DropDownList[] _consumerFieldNames;

			// Token: 0x04003A27 RID: 14887
			private RowToParametersTransformer _owner;

			// Token: 0x04003A28 RID: 14888
			private const string consumerFieldNameID = "ConsumerFieldName";
		}
	}
}
