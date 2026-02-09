using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005E RID: 94
	public sealed class ArrayOfObjectSerializer89 : XmlSerializer1
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00016115 File Offset: 0x00014315
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mtResponse", "http://tempuri.org/");
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00016127 File Offset: 0x00014327
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read49_mtResponse();
		}
	}
}
