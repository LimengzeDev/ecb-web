using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039B RID: 923
	[Browsable(false)]
	public sealed class CompleteWizardStep : TemplatedWizardStep
	{
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x000904B7 File Offset: 0x0008E6B7
		// (set) Token: 0x06002C32 RID: 11314 RVA: 0x000904BF File Offset: 0x0008E6BF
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
				throw new HttpException(SR.GetString("CompleteWizardStep_OnlyAllowedInCreateUserWizard"));
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x000098C3 File Offset: 0x00007AC3
		// (set) Token: 0x06002C34 RID: 11316 RVA: 0x000904E3 File Offset: 0x0008E6E3
		[Browsable(false)]
		[Themeable(false)]
		[Filterable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override WizardStepType StepType
		{
			get
			{
				return WizardStepType.Complete;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_StepTypeCannotBeSet"));
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x000904F4 File Offset: 0x0008E6F4
		// (set) Token: 0x06002C36 RID: 11318 RVA: 0x00090517 File Offset: 0x0008E717
		[Localizable(true)]
		[WebSysDefaultValue("CreateUserWizard_DefaultCompleteTitleText")]
		public override string Title
		{
			get
			{
				string titleInternal = base.TitleInternal;
				if (titleInternal == null)
				{
					return SR.GetString("CreateUserWizard_DefaultCompleteTitleText");
				}
				return titleInternal;
			}
			set
			{
				base.Title = value;
			}
		}
	}
}
