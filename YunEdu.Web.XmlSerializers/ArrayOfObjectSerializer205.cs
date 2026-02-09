using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D2 RID: 210
	public sealed class ArrayOfObjectSerializer205 : XmlSerializer1
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x0001741D File Offset: 0x0001561D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0001742F File Offset: 0x0001562F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read107_GetUserCountResponse();
		}
	}
}
