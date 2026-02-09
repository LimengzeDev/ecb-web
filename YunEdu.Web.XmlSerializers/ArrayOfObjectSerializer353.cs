using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000166 RID: 358
	public sealed class ArrayOfObjectSerializer353 : XmlSerializer1
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x00018C65 File Offset: 0x00016E65
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00018C77 File Offset: 0x00016E77
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read181_GetCountryCountyResponse();
		}
	}
}
