using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005A RID: 90
	public sealed class ArrayOfObjectSerializer85 : XmlSerializer1
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0001606D File Offset: 0x0001426D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetGaoDuanResponse", "http://tempuri.org/");
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0001607F File Offset: 0x0001427F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read47_GetGaoDuanResponse();
		}
	}
}
