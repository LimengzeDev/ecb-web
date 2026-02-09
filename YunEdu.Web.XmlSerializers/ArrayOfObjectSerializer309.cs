using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013A RID: 314
	public sealed class ArrayOfObjectSerializer309 : XmlSerializer1
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x0001852D File Offset: 0x0001672D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001853F File Offset: 0x0001673F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read159_GetAgeCountResponse();
		}
	}
}
