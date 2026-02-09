using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000172 RID: 370
	public sealed class ArrayOfObjectSerializer365 : XmlSerializer1
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x00018E5D File Offset: 0x0001705D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00018E6F File Offset: 0x0001706F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read187_GetUserStatusResponse();
		}
	}
}
