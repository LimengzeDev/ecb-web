using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010E RID: 270
	public sealed class ArrayOfObjectSerializer265 : XmlSerializer1
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x00017DF5 File Offset: 0x00015FF5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00017E07 File Offset: 0x00016007
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read137_GetCountryCountyResponse();
		}
	}
}
