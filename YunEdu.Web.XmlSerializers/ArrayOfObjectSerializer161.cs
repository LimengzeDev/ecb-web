using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A6 RID: 166
	public sealed class ArrayOfObjectSerializer161 : XmlSerializer1
	{
		// Token: 0x06000367 RID: 871 RVA: 0x00016CE5 File Offset: 0x00014EE5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("ChargUpResponse", "http://tempuri.org/");
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00016CF7 File Offset: 0x00014EF7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read85_ChargUpResponse();
		}
	}
}
