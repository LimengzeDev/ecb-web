using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D7 RID: 215
	public sealed class ArrayOfObjectSerializer210 : XmlSerializer1
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x000174EC File Offset: 0x000156EC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000174FE File Offset: 0x000156FE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write110_GetAuditCountInHeaders((object[])objectToSerialize);
		}
	}
}
