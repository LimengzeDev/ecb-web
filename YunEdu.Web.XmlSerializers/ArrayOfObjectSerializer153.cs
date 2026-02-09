using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009E RID: 158
	public sealed class ArrayOfObjectSerializer153 : XmlSerializer1
	{
		// Token: 0x0600034F RID: 847 RVA: 0x00016B95 File Offset: 0x00014D95
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSEx_RResponse", "http://tempuri.org/");
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00016BA7 File Offset: 0x00014DA7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read81_SendSMSEx_RResponse();
		}
	}
}
