using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200056F RID: 1391
	internal abstract class TransformerConfigurationWizardBase : Wizard, ITransformerConfigurationControl
	{
		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x0600469A RID: 18074
		protected abstract PropertyDescriptorCollection ConsumerSchema { get; }

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x0600469B RID: 18075 RVA: 0x000E98D3 File Offset: 0x000E7AD3
		// (set) Token: 0x0600469C RID: 18076 RVA: 0x000E98DB File Offset: 0x000E7ADB
		protected string[] OldConsumerNames
		{
			get
			{
				return this._oldConsumerNames;
			}
			set
			{
				this._oldConsumerNames = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x0600469D RID: 18077 RVA: 0x000E98E4 File Offset: 0x000E7AE4
		// (set) Token: 0x0600469E RID: 18078 RVA: 0x000E98EC File Offset: 0x000E7AEC
		protected string[] OldProviderNames
		{
			get
			{
				return this._oldProviderNames;
			}
			set
			{
				this._oldProviderNames = value;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x0600469F RID: 18079
		protected abstract PropertyDescriptorCollection ProviderSchema { get; }

		// Token: 0x14000110 RID: 272
		// (add) Token: 0x060046A0 RID: 18080 RVA: 0x000E98F5 File Offset: 0x000E7AF5
		// (remove) Token: 0x060046A1 RID: 18081 RVA: 0x000E9908 File Offset: 0x000E7B08
		public event EventHandler Cancelled
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
		}

		// Token: 0x14000111 RID: 273
		// (add) Token: 0x060046A2 RID: 18082 RVA: 0x000E991B File Offset: 0x000E7B1B
		// (remove) Token: 0x060046A3 RID: 18083 RVA: 0x000E992E File Offset: 0x000E7B2E
		public event EventHandler Succeeded
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
		}

		// Token: 0x060046A4 RID: 18084
		protected abstract void CreateWizardSteps();

		// Token: 0x060046A5 RID: 18085 RVA: 0x000E9944 File Offset: 0x000E7B44
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState == null)
			{
				this.CreateWizardSteps();
				base.LoadControlState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 3)
			{
				throw new ArgumentException(SR.GetString("Invalid_ControlState"));
			}
			if (array[1] != null)
			{
				this.OldProviderNames = (string[])array[1];
			}
			if (array[2] != null)
			{
				this.OldConsumerNames = (string[])array[2];
			}
			this.CreateWizardSteps();
			base.LoadControlState(array[0]);
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x000E99B4 File Offset: 0x000E7BB4
		protected override void OnCancelButtonClick(EventArgs e)
		{
			this.OnCancelled(EventArgs.Empty);
			base.OnCancelButtonClick(e);
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x000E99C8 File Offset: 0x000E7BC8
		private void OnCancelled(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventCancelled];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x000E99F6 File Offset: 0x000E7BF6
		protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			this.OnSucceeded(EventArgs.Empty);
			base.OnFinishButtonClick(e);
		}

		// Token: 0x060046A9 RID: 18089 RVA: 0x000E9A0C File Offset: 0x000E7C0C
		protected internal override void OnInit(EventArgs e)
		{
			this.DisplayCancelButton = true;
			this.DisplaySideBar = false;
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
				this.Page.PreRenderComplete += this.OnPagePreRenderComplete;
			}
			base.OnInit(e);
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x000E9A5C File Offset: 0x000E7C5C
		private void OnPagePreRenderComplete(object sender, EventArgs e)
		{
			string[] array = this.ConvertSchemaToArray(this.ProviderSchema);
			string[] array2 = this.ConvertSchemaToArray(this.ConsumerSchema);
			if (this.StringArraysDifferent(array, this.OldProviderNames) || this.StringArraysDifferent(array2, this.OldConsumerNames) || this.WizardSteps.Count == 0)
			{
				this.OldProviderNames = array;
				this.OldConsumerNames = array2;
				this.WizardSteps.Clear();
				base.ClearChildState();
				this.CreateWizardSteps();
				this.ActiveStepIndex = 0;
			}
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x000E9ADC File Offset: 0x000E7CDC
		private string[] ConvertSchemaToArray(PropertyDescriptorCollection schema)
		{
			string[] array = null;
			if (schema != null && schema.Count > 0)
			{
				array = new string[schema.Count * 2];
				for (int i = 0; i < schema.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = schema[i];
					if (propertyDescriptor != null)
					{
						array[2 * i] = propertyDescriptor.DisplayName;
						array[2 * i + 1] = propertyDescriptor.Name;
					}
				}
			}
			return array;
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x000E9B3C File Offset: 0x000E7D3C
		private void OnSucceeded(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventSucceeded];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x000E9B6C File Offset: 0x000E7D6C
		protected internal override object SaveControlState()
		{
			object[] array = new object[]
			{
				base.SaveControlState(),
				this.OldProviderNames,
				this.OldConsumerNames
			};
			for (int i = 0; i < 3; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x000E9BB0 File Offset: 0x000E7DB0
		private bool StringArraysDifferent(string[] arrA, string[] arrB)
		{
			int num = (arrA == null) ? 0 : arrA.Length;
			int num2 = (arrB == null) ? 0 : arrB.Length;
			if (num != num2)
			{
				return true;
			}
			for (int i = 0; i < num2; i++)
			{
				if (arrA[i] != arrB[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040026AF RID: 9903
		private string[] _oldProviderNames;

		// Token: 0x040026B0 RID: 9904
		private string[] _oldConsumerNames;

		// Token: 0x040026B1 RID: 9905
		private const int baseIndex = 0;

		// Token: 0x040026B2 RID: 9906
		private const int oldProviderNamesIndex = 1;

		// Token: 0x040026B3 RID: 9907
		private const int oldConsumerNamesIndex = 2;

		// Token: 0x040026B4 RID: 9908
		private const int controlStateArrayLength = 3;

		// Token: 0x040026B5 RID: 9909
		private static readonly object EventCancelled = new object();

		// Token: 0x040026B6 RID: 9910
		private static readonly object EventSucceeded = new object();
	}
}
