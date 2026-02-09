using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007A RID: 122
	public sealed class ArrayOfObjectSerializer117 : XmlSerializer1
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x000165AD File Offset: 0x000147AD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mo2Response", "http://tempuri.org/");
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000165BF File Offset: 0x000147BF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read63_mo2Response();
		}
	}
}
