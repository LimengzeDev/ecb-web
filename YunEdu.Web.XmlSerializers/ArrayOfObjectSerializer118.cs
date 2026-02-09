using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007B RID: 123
	public sealed class ArrayOfObjectSerializer118 : XmlSerializer1
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x000165D4 File Offset: 0x000147D4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mo2InHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000165E6 File Offset: 0x000147E6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write64_mo2InHeaders((object[])objectToSerialize);
		}
	}
}
