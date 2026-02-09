using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000079 RID: 121
	public sealed class ArrayOfObjectSerializer116 : XmlSerializer1
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x00016580 File Offset: 0x00014780
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mo2", "http://tempuri.org/");
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00016592 File Offset: 0x00014792
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write63_mo2((object[])objectToSerialize);
		}
	}
}
