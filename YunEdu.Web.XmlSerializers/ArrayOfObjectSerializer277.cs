using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011A RID: 282
	public sealed class ArrayOfObjectSerializer277 : XmlSerializer1
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x00017FED File Offset: 0x000161ED
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00017FFF File Offset: 0x000161FF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read143_GetUserStatusResponse();
		}
	}
}
