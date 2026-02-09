using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DE RID: 222
	public sealed class ArrayOfObjectSerializer217 : XmlSerializer1
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00017615 File Offset: 0x00015815
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00017627 File Offset: 0x00015827
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read113_GetSexCountResponse();
		}
	}
}
