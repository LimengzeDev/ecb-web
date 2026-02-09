using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014E RID: 334
	public sealed class ArrayOfObjectSerializer329 : XmlSerializer1
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x00018875 File Offset: 0x00016A75
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00018887 File Offset: 0x00016A87
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read169_GetStatisticsResponse();
		}
	}
}
