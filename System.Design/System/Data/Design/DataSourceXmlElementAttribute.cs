using System;

namespace System.Data.Design
{
	// Token: 0x02000229 RID: 553
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class DataSourceXmlElementAttribute : DataSourceXmlSerializationAttribute
	{
		// Token: 0x06001490 RID: 5264 RVA: 0x00076095 File Offset: 0x00074295
		internal DataSourceXmlElementAttribute() : this(null)
		{
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00076066 File Offset: 0x00074266
		internal DataSourceXmlElementAttribute(string elementName)
		{
			base.Name = elementName;
		}
	}
}
