using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000058 RID: 88
	public sealed class ArrayOfObjectSerializer83 : XmlSerializer1
	{
		// Token: 0x0600027D RID: 637 RVA: 0x00016019 File Offset: 0x00014219
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SetGaoDuanResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001602B File Offset: 0x0001422B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read46_SetGaoDuanResponseOutHeaders();
		}
	}
}
