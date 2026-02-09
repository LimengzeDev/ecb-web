using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016D RID: 365
	public sealed class ArrayOfObjectSerializer360 : XmlSerializer1
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x00018D88 File Offset: 0x00016F88
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00018D9A File Offset: 0x00016F9A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write185_GetDataCount((object[])objectToSerialize);
		}
	}
}
