using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000076 RID: 118
	public sealed class ArrayOfObjectSerializer113 : XmlSerializer1
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00016505 File Offset: 0x00014705
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("moResponse", "http://tempuri.org/");
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00016517 File Offset: 0x00014717
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read61_moResponse();
		}
	}
}
