using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003C RID: 60
	public sealed class ArrayOfObjectSerializer55 : XmlSerializer1
	{
		// Token: 0x06000229 RID: 553 RVA: 0x00015B81 File Offset: 0x00013D81
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("bianliangResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00015B93 File Offset: 0x00013D93
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read32_bianliangResponseOutHeaders();
		}
	}
}
