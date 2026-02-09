using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000092 RID: 146
	public sealed class ArrayOfObjectSerializer141 : XmlSerializer1
	{
		// Token: 0x0600032B RID: 811 RVA: 0x0001699D File Offset: 0x00014B9D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSResponse", "http://tempuri.org/");
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000169AF File Offset: 0x00014BAF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read75_SendSMSResponse();
		}
	}
}
