using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012E RID: 302
	public sealed class ArrayOfObjectSerializer297 : XmlSerializer1
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x00018335 File Offset: 0x00016535
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00018347 File Offset: 0x00016547
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read153_GetAuditCountResponse();
		}
	}
}
