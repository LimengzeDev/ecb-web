using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000508 RID: 1288
	public class ValidatedControlConverter : ControlIDConverter
	{
		// Token: 0x060040F7 RID: 16631 RVA: 0x000D476C File Offset: 0x000D296C
		protected override bool FilterControl(Control control)
		{
			ValidationPropertyAttribute validationPropertyAttribute = (ValidationPropertyAttribute)TypeDescriptor.GetAttributes(control)[typeof(ValidationPropertyAttribute)];
			return validationPropertyAttribute != null && validationPropertyAttribute.Name != null;
		}
	}
}
