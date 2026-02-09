using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000EA RID: 234
	public sealed class ArrayOfObjectSerializer229 : XmlSerializer1
	{
		// Token: 0x06000433 RID: 1075 RVA: 0x0001780D File Offset: 0x00015A0D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001781F File Offset: 0x00015A1F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read119_GetEliteTeaCountResponse();
		}
	}
}
