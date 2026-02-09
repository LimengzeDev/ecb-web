using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000168 RID: 360
	public sealed class ArrayOfObjectSerializer355 : XmlSerializer1
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x00018CB9 File Offset: 0x00016EB9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00018CCB File Offset: 0x00016ECB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read182_Item();
		}
	}
}
