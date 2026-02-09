using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008A RID: 138
	public sealed class ArrayOfObjectSerializer133 : XmlSerializer1
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0001684D File Offset: 0x00014A4D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("msgidResponse", "http://tempuri.org/");
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0001685F File Offset: 0x00014A5F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read71_msgidResponse();
		}
	}
}
