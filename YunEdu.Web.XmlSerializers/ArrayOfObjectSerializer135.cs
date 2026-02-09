using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008C RID: 140
	public sealed class ArrayOfObjectSerializer135 : XmlSerializer1
	{
		// Token: 0x06000319 RID: 793 RVA: 0x000168A1 File Offset: 0x00014AA1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("msgidResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000168B3 File Offset: 0x00014AB3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read72_msgidResponseOutHeaders();
		}
	}
}
