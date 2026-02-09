using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000165 RID: 357
	public sealed class ArrayOfObjectSerializer352 : XmlSerializer1
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00018C38 File Offset: 0x00016E38
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCounty", "http://www.jxteacher.com/");
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00018C4A File Offset: 0x00016E4A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write181_GetCountryCounty((object[])objectToSerialize);
		}
	}
}
