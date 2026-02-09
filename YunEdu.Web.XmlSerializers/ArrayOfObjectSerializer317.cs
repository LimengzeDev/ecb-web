using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000142 RID: 322
	public sealed class ArrayOfObjectSerializer317 : XmlSerializer1
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x0001867D File Offset: 0x0001687D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001868F File Offset: 0x0001688F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read163_GetEliteTeaCountResponse();
		}
	}
}
