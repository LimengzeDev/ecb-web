using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001A RID: 26
	public sealed class ArrayOfObjectSerializer21 : XmlSerializer1
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x000155ED File Offset: 0x000137ED
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_uexResponse", "http://tempuri.org/");
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000155FF File Offset: 0x000137FF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read15_mdMmsSend_uexResponse();
		}
	}
}
