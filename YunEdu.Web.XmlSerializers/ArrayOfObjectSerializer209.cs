using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D6 RID: 214
	public sealed class ArrayOfObjectSerializer209 : XmlSerializer1
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x000174C5 File Offset: 0x000156C5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000174D7 File Offset: 0x000156D7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read109_GetAuditCountResponse();
		}
	}
}
