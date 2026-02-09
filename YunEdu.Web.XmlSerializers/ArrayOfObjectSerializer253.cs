using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000102 RID: 258
	public sealed class ArrayOfObjectSerializer253 : XmlSerializer1
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x00017BFD File Offset: 0x00015DFD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00017C0F File Offset: 0x00015E0F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read131_GetUserInfomationResponse();
		}
	}
}
