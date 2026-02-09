using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E4 RID: 228
	public sealed class ArrayOfObjectSerializer223 : XmlSerializer1
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00017711 File Offset: 0x00015911
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00017723 File Offset: 0x00015923
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read116_GetAgeCountResponseOutHeaders();
		}
	}
}
