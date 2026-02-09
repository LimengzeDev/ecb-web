using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A5 RID: 165
	public sealed class ArrayOfObjectSerializer160 : XmlSerializer1
	{
		// Token: 0x06000364 RID: 868 RVA: 0x00016CB8 File Offset: 0x00014EB8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("ChargUp", "http://tempuri.org/");
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00016CCA File Offset: 0x00014ECA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write85_ChargUp((object[])objectToSerialize);
		}
	}
}
