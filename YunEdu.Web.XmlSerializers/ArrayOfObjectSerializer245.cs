using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FA RID: 250
	public sealed class ArrayOfObjectSerializer245 : XmlSerializer1
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x00017AAD File Offset: 0x00015CAD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00017ABF File Offset: 0x00015CBF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read127_GetDataSetResponse();
		}
	}
}
