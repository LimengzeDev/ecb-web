using System;

namespace System.Data.Design
{
	// Token: 0x0200022C RID: 556
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class DataSourceXmlSubItemAttribute : DataSourceXmlSerializationAttribute
	{
		// Token: 0x060014A2 RID: 5282 RVA: 0x00076964 File Offset: 0x00074B64
		internal DataSourceXmlSubItemAttribute()
		{
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0007696C File Offset: 0x00074B6C
		internal DataSourceXmlSubItemAttribute(Type itemType)
		{
			base.ItemType = itemType;
		}
	}
}
