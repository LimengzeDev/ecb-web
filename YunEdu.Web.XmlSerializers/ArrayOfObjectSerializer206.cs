using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D3 RID: 211
	public sealed class ArrayOfObjectSerializer206 : XmlSerializer1
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x00017444 File Offset: 0x00015644
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00017456 File Offset: 0x00015656
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write108_GetUserCountInHeaders((object[])objectToSerialize);
		}
	}
}
