using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012F RID: 303
	public sealed class ArrayOfObjectSerializer298 : XmlSerializer1
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x0001835C File Offset: 0x0001655C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001836E File Offset: 0x0001656E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write154_GetAuditCountInHeaders((object[])objectToSerialize);
		}
	}
}
