using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000085 RID: 133
	public sealed class ArrayOfObjectSerializer128 : XmlSerializer1
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00016778 File Offset: 0x00014978
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2DES", "http://tempuri.org/");
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001678A File Offset: 0x0001498A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write69_report2DES((object[])objectToSerialize);
		}
	}
}
