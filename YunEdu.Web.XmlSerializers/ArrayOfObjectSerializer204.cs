using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D1 RID: 209
	public sealed class ArrayOfObjectSerializer204 : XmlSerializer1
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x000173F0 File Offset: 0x000155F0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00017402 File Offset: 0x00015602
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write107_GetUserCount((object[])objectToSerialize);
		}
	}
}
