using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016A RID: 362
	public sealed class ArrayOfObjectSerializer357 : XmlSerializer1
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x00018D0D File Offset: 0x00016F0D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00018D1F File Offset: 0x00016F1F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read183_GetDataResponse();
		}
	}
}
