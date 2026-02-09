using System;
using System.ComponentModel;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000013 RID: 19
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate | AttributeTargets.ReturnValue, AllowMultiple = false, Inherited = true)]
	internal class ResDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00004B58 File Offset: 0x00003B58
		public ResDescriptionAttribute(string resourceName)
		{
			base.DescriptionValue = Util.GetStringResource(resourceName);
		}
	}
}
