using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FF RID: 255
	public sealed class ArrayOfObjectSerializer250 : XmlSerializer1
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x00017B7C File Offset: 0x00015D7C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00017B8E File Offset: 0x00015D8E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write130_GetUserTransferInHeaders((object[])objectToSerialize);
		}
	}
}
