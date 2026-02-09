using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200051C RID: 1308
	public sealed class WizardStepControlBuilder : ControlBuilder
	{
		// Token: 0x06004240 RID: 16960 RVA: 0x000D8538 File Offset: 0x000D6738
		internal override void SetParentBuilder(ControlBuilder parentBuilder)
		{
			if (base.Parser.FInDesigner || base.Parser is PageThemeParser)
			{
				return;
			}
			if (parentBuilder.ControlType == null || !typeof(WizardStepCollection).IsAssignableFrom(parentBuilder.ControlType))
			{
				throw new HttpException(SR.GetString("WizardStep_WrongContainment"));
			}
			base.SetParentBuilder(parentBuilder);
		}
	}
}
