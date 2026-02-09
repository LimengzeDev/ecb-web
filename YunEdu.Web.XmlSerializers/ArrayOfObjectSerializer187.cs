using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C0 RID: 192
	public sealed class ArrayOfObjectSerializer187 : XmlSerializer1
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00017129 File Offset: 0x00015329
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNEXResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001713B File Offset: 0x0001533B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read98_UDPSIGNEXResponseOutHeaders();
		}
	}
}
