using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000167 RID: 359
	public sealed class ArrayOfObjectSerializer354 : XmlSerializer1
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x00018C8C File Offset: 0x00016E8C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00018C9E File Offset: 0x00016E9E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write182_GetCountryCountyInHeaders((object[])objectToSerialize);
		}
	}
}
