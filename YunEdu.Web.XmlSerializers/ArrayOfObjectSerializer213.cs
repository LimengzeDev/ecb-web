using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DA RID: 218
	public sealed class ArrayOfObjectSerializer213 : XmlSerializer1
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x0001756D File Offset: 0x0001576D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001757F File Offset: 0x0001577F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read111_GetAddInfomationCountResponse();
		}
	}
}
