using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F6 RID: 246
	public sealed class ArrayOfObjectSerializer241 : XmlSerializer1
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x00017A05 File Offset: 0x00015C05
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00017A17 File Offset: 0x00015C17
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read125_GetStatisticsResponse();
		}
	}
}
