using System;
using System.CodeDom.Compiler;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200051D RID: 1309
	[Bindable(false)]
	[ControlBuilder(typeof(WizardStepControlBuilder))]
	[ToolboxItem(false)]
	public abstract class WizardStepBase : View
	{
		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06004242 RID: 16962 RVA: 0x000D859C File Offset: 0x000D679C
		// (set) Token: 0x06004243 RID: 16963 RVA: 0x000D85C5 File Offset: 0x000D67C5
		[WebCategory("Behavior")]
		[Themeable(false)]
		[Filterable(false)]
		[DefaultValue(true)]
		[WebSysDescription("WizardStep_AllowReturn")]
		public virtual bool AllowReturn
		{
			get
			{
				object obj = this.ViewState["AllowReturn"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowReturn"] = value;
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06004244 RID: 16964 RVA: 0x000D85DD File Offset: 0x000D67DD
		// (set) Token: 0x06004245 RID: 16965 RVA: 0x000D85E5 File Offset: 0x000D67E5
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06004246 RID: 16966 RVA: 0x000696D8 File Offset: 0x000678D8
		// (set) Token: 0x06004247 RID: 16967 RVA: 0x000D85F0 File Offset: 0x000D67F0
		public override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				if (this.Owner != null && this.Owner.DesignMode)
				{
					if (!CodeGenerator.IsValidLanguageIndependentIdentifier(value))
					{
						throw new ArgumentException(SR.GetString("Invalid_identifier", new object[]
						{
							value
						}));
					}
					if (value != null && value.Equals(this.Owner.ID, StringComparison.OrdinalIgnoreCase))
					{
						throw new ArgumentException(SR.GetString("Id_already_used", new object[]
						{
							value
						}));
					}
					foreach (object obj in this.Owner.WizardSteps)
					{
						WizardStepBase wizardStepBase = (WizardStepBase)obj;
						if (wizardStepBase != this && wizardStepBase.ID != null && wizardStepBase.ID.Equals(value, StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(SR.GetString("Id_already_used", new object[]
							{
								value
							}));
						}
					}
				}
				base.ID = value;
			}
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06004248 RID: 16968 RVA: 0x000D86F4 File Offset: 0x000D68F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		[WebSysDescription("WizardStep_Name")]
		public virtual string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Title))
				{
					return this.Title;
				}
				if (!string.IsNullOrEmpty(this.ID))
				{
					return this.ID;
				}
				return null;
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06004249 RID: 16969 RVA: 0x000D871F File Offset: 0x000D691F
		// (set) Token: 0x0600424A RID: 16970 RVA: 0x000D8727 File Offset: 0x000D6927
		internal virtual Wizard Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600424B RID: 16971 RVA: 0x000D8730 File Offset: 0x000D6930
		// (set) Token: 0x0600424C RID: 16972 RVA: 0x000D875C File Offset: 0x000D695C
		[WebCategory("Behavior")]
		[DefaultValue(WizardStepType.Auto)]
		[WebSysDescription("WizardStep_StepType")]
		public virtual WizardStepType StepType
		{
			get
			{
				object obj = this.ViewState["StepType"];
				if (obj != null)
				{
					return (WizardStepType)obj;
				}
				return WizardStepType.Auto;
			}
			set
			{
				if (value < WizardStepType.Auto || value > WizardStepType.Step)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.StepType != value)
				{
					this.ViewState["StepType"] = value;
					if (this.Owner != null)
					{
						this.Owner.OnWizardStepsChanged();
					}
				}
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600424D RID: 16973 RVA: 0x000D87B0 File Offset: 0x000D69B0
		// (set) Token: 0x0600424E RID: 16974 RVA: 0x000D87DD File Offset: 0x000D69DD
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("WizardStep_Title")]
		public virtual string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (this.Title != value)
				{
					this.ViewState["Title"] = value;
					if (this.Owner != null)
					{
						this.Owner.OnWizardStepsChanged();
					}
				}
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600424F RID: 16975 RVA: 0x000D8811 File Offset: 0x000D6A11
		internal string TitleInternal
		{
			get
			{
				return (string)this.ViewState["Title"];
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06004250 RID: 16976 RVA: 0x000D8828 File Offset: 0x000D6A28
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[WebCategory("Appearance")]
		public Wizard Wizard
		{
			get
			{
				return this.Owner;
			}
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x000D8830 File Offset: 0x000D6A30
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				if (this.Owner != null && (this.ViewState["Title"] != null || this.ViewState["StepType"] != null))
				{
					this.Owner.OnWizardStepsChanged();
				}
			}
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x000D887E File Offset: 0x000D6A7E
		protected internal override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Owner == null && !base.DesignMode)
			{
				throw new InvalidOperationException(SR.GetString("WizardStep_WrongContainment"));
			}
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x000D88A7 File Offset: 0x000D6AA7
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			if (!this.Owner.ShouldRenderChildControl)
			{
				return;
			}
			base.RenderChildren(writer);
		}

		// Token: 0x0400255C RID: 9564
		private Wizard _owner;
	}
}
