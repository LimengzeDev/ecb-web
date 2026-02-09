using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007C RID: 124
	public sealed class ArrayOfObjectSerializer119 : XmlSerializer1
	{
		// Token: 0x060002E9 RID: 745 RVA: 0x00016601 File Offset: 0x00014801
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mo2ResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00016613 File Offset: 0x00014813
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read64_mo2ResponseOutHeaders();
		}
	}
}
