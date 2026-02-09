using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000C RID: 12
	public sealed class ArrayOfObjectSerializer7 : XmlSerializer1
	{
		// Token: 0x06000199 RID: 409 RVA: 0x000153A1 File Offset: 0x000135A1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("fileMTResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000153B3 File Offset: 0x000135B3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read8_fileMTResponseOutHeaders();
		}
	}
}
