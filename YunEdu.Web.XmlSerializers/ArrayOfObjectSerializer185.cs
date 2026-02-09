using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BE RID: 190
	public sealed class ArrayOfObjectSerializer185 : XmlSerializer1
	{
		// Token: 0x060003AF RID: 943 RVA: 0x000170D5 File Offset: 0x000152D5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNEXResponse", "http://tempuri.org/");
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000170E7 File Offset: 0x000152E7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read97_UDPSIGNEXResponse();
		}
	}
}
