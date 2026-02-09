using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BA RID: 186
	public sealed class ArrayOfObjectSerializer181 : XmlSerializer1
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0001702D File Offset: 0x0001522D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNResponse", "http://tempuri.org/");
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001703F File Offset: 0x0001523F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read95_UDPSIGNResponse();
		}
	}
}
