using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000174 RID: 372
	public sealed class ArrayOfObjectSerializer367 : XmlSerializer1
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x00018EB1 File Offset: 0x000170B1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00018EC3 File Offset: 0x000170C3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read188_Item();
		}
	}
}
