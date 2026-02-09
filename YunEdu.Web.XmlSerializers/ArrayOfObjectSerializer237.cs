using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F2 RID: 242
	public sealed class ArrayOfObjectSerializer237 : XmlSerializer1
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x0001795D File Offset: 0x00015B5D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001796F File Offset: 0x00015B6F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read123_CheckIdCardResponse();
		}
	}
}
