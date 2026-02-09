using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E2 RID: 226
	public sealed class ArrayOfObjectSerializer221 : XmlSerializer1
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x000176BD File Offset: 0x000158BD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x000176CF File Offset: 0x000158CF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read115_GetAgeCountResponse();
		}
	}
}
