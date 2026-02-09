using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009C RID: 156
	public sealed class ArrayOfObjectSerializer151 : XmlSerializer1
	{
		// Token: 0x06000349 RID: 841 RVA: 0x00016B41 File Offset: 0x00014D41
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSExResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00016B53 File Offset: 0x00014D53
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read80_SendSMSExResponseOutHeaders();
		}
	}
}
