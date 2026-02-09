using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012A RID: 298
	public sealed class ArrayOfObjectSerializer293 : XmlSerializer1
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x0001828D File Offset: 0x0001648D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001829F File Offset: 0x0001649F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read151_GetUserCountResponse();
		}
	}
}
