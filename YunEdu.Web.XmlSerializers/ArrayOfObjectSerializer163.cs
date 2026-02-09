using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A8 RID: 168
	public sealed class ArrayOfObjectSerializer163 : XmlSerializer1
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00016D39 File Offset: 0x00014F39
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("ChargUpResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00016D4B File Offset: 0x00014F4B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read86_ChargUpResponseOutHeaders();
		}
	}
}
