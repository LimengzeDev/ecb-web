using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013E RID: 318
	public sealed class ArrayOfObjectSerializer313 : XmlSerializer1
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x000185D5 File Offset: 0x000167D5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000185E7 File Offset: 0x000167E7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read161_GetSubjectCountResponse();
		}
	}
}
