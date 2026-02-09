using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D5 RID: 213
	public sealed class ArrayOfObjectSerializer208 : XmlSerializer1
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x00017498 File Offset: 0x00015698
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000174AA File Offset: 0x000156AA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write109_GetAuditCount((object[])objectToSerialize);
		}
	}
}
