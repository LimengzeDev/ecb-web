using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000011 RID: 17
	public sealed class ArrayOfObjectSerializer12 : XmlSerializer1
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00015470 File Offset: 0x00013670
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend", "http://tempuri.org/");
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00015482 File Offset: 0x00013682
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write11_mdMmsSend((object[])objectToSerialize);
		}
	}
}
