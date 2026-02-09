using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BC RID: 188
	public sealed class ArrayOfObjectSerializer183 : XmlSerializer1
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00017081 File Offset: 0x00015281
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00017093 File Offset: 0x00015293
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read96_UDPSIGNResponseOutHeaders();
		}
	}
}
