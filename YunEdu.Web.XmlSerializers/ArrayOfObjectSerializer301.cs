using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000132 RID: 306
	public sealed class ArrayOfObjectSerializer301 : XmlSerializer1
	{
		// Token: 0x0600050B RID: 1291 RVA: 0x000183DD File Offset: 0x000165DD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000183EF File Offset: 0x000165EF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read155_GetAddInfomationCountResponse();
		}
	}
}
