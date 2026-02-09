using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000006 RID: 6
	public sealed class ArrayOfObjectSerializer1 : XmlSerializer1
	{
		// Token: 0x06000187 RID: 391 RVA: 0x000152A5 File Offset: 0x000134A5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("gxmtResponse", "http://tempuri.org/");
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000152B7 File Offset: 0x000134B7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read5_gxmtResponse();
		}
	}
}
