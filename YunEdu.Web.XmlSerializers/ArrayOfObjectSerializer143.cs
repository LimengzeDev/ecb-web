using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000094 RID: 148
	public sealed class ArrayOfObjectSerializer143 : XmlSerializer1
	{
		// Token: 0x06000331 RID: 817 RVA: 0x000169F1 File Offset: 0x00014BF1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00016A03 File Offset: 0x00014C03
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read76_SendSMSResponseOutHeaders();
		}
	}
}
