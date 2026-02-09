using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F0 RID: 1264
	public class TargetConverter : StringConverter
	{
		// Token: 0x06003F00 RID: 16128 RVA: 0x000CA908 File Offset: 0x000C8B08
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				this.values = new TypeConverter.StandardValuesCollection(TargetConverter.targetValues);
			}
			return this.values;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04002423 RID: 9251
		private static string[] targetValues = new string[]
		{
			"_blank",
			"_parent",
			"_search",
			"_self",
			"_top"
		};

		// Token: 0x04002424 RID: 9252
		private TypeConverter.StandardValuesCollection values;
	}
}
