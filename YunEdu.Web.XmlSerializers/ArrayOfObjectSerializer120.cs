using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007D RID: 125
	public sealed class ArrayOfObjectSerializer120 : XmlSerializer1
	{
		// Token: 0x060002EC RID: 748 RVA: 0x00016628 File Offset: 0x00014828
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report", "http://tempuri.org/");
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001663A File Offset: 0x0001483A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write65_report((object[])objectToSerialize);
		}
	}
}
