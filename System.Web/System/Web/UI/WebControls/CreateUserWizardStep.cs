using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003AA RID: 938
	[Browsable(false)]
	public sealed class CreateUserWizardStep : TemplatedWizardStep
	{
		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x000943EB File Offset: 0x000925EB
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x000943F3 File Offset: 0x000925F3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AllowReturn
		{
			get
			{
				return this.AllowReturnInternal;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_AllowReturnCannotBeSet"));
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x00094404 File Offset: 0x00092604
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x0009442D File Offset: 0x0009262D
		internal bool AllowReturnInternal
		{
			get
			{
				object obj = this.ViewState["AllowReturnInternal"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowReturnInternal"] = value;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x000904B7 File Offset: 0x0008E6B7
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x00094445 File Offset: 0x00092645
		internal override Wizard Owner
		{
			get
			{
				return base.Owner;
			}
			set
			{
				if (value is CreateUserWizard || value == null)
				{
					base.Owner = value;
					return;
				}
				throw new HttpException(SR.GetString("CreateUserWizardStep_OnlyAllowedInCreateUserWizard"));
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x0009446C File Offset: 0x0009266C
		// (set) Token: 0x06002D55 RID: 11605 RVA: 0x00090517 File Offset: 0x0008E717
		[Localizable(true)]
		[WebSysDefaultValue("CreateUserWizard_DefaultCreateUserTitleText")]
		public override string Title
		{
			get
			{
				string titleInternal = base.TitleInternal;
				if (titleInternal == null)
				{
					return SR.GetString("CreateUserWizard_DefaultCreateUserTitleText");
				}
				return titleInternal;
			}
			set
			{
				base.Title = value;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x0009448F File Offset: 0x0009268F
		// (set) Token: 0x06002D57 RID: 11607 RVA: 0x000904E3 File Offset: 0x0008E6E3
		[Browsable(false)]
		[Themeable(false)]
		[Filterable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override WizardStepType StepType
		{
			get
			{
				return base.StepType;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_StepTypeCannotBeSet"));
			}
		}
	}
}
