using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009A RID: 154
	public sealed class ArrayOfObjectSerializer149 : XmlSerializer1
	{
		// Token: 0x06000343 RID: 835 RVA: 0x00016AED File Offset: 0x00014CED
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSExResponse", "http://tempuri.org/");
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00016AFF File Offset: 0x00014CFF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read79_SendSMSExResponse();
		}
	}
}
