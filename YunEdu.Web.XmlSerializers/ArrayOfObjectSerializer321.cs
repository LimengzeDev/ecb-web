using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000146 RID: 326
	public sealed class ArrayOfObjectSerializer321 : XmlSerializer1
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x00018725 File Offset: 0x00016925
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00018737 File Offset: 0x00016937
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read165_CheckTeacherResponse();
		}
	}
}
