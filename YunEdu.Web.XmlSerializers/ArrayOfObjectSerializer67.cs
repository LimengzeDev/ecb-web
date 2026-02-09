using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000048 RID: 72
	public sealed class ArrayOfObjectSerializer67 : XmlSerializer1
	{
		// Token: 0x0600024D RID: 589 RVA: 0x00015D79 File Offset: 0x00013F79
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SMSTestResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00015D8B File Offset: 0x00013F8B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read38_SMSTestResponseOutHeaders();
		}
	}
}
