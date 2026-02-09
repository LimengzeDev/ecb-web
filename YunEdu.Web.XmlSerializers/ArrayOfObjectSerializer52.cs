using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000039 RID: 57
	public sealed class ArrayOfObjectSerializer52 : XmlSerializer1
	{
		// Token: 0x06000220 RID: 544 RVA: 0x00015B00 File Offset: 0x00013D00
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("bianliang", "http://tempuri.org/");
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00015B12 File Offset: 0x00013D12
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write31_bianliang((object[])objectToSerialize);
		}
	}
}
