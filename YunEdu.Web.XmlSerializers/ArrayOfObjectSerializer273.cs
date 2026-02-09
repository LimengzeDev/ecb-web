using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000116 RID: 278
	public sealed class ArrayOfObjectSerializer273 : XmlSerializer1
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00017F45 File Offset: 0x00016145
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017F57 File Offset: 0x00016157
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read141_GetDataCountResponse();
		}
	}
}
