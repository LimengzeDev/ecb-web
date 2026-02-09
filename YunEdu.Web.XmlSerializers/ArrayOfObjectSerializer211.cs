using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D8 RID: 216
	public sealed class ArrayOfObjectSerializer211 : XmlSerializer1
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x00017519 File Offset: 0x00015719
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001752B File Offset: 0x0001572B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read110_Item();
		}
	}
}
