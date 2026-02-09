using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016C RID: 364
	public sealed class ArrayOfObjectSerializer359 : XmlSerializer1
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x00018D61 File Offset: 0x00016F61
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00018D73 File Offset: 0x00016F73
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read184_GetDataResponseOutHeaders();
		}
	}
}
