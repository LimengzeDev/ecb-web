using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AA RID: 170
	public sealed class ArrayOfObjectSerializer165 : XmlSerializer1
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00016D8D File Offset: 0x00014F8D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetBalanceResponse", "http://tempuri.org/");
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00016D9F File Offset: 0x00014F9F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read87_GetBalanceResponse();
		}
	}
}
