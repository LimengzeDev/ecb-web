using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000114 RID: 276
	public sealed class ArrayOfObjectSerializer271 : XmlSerializer1
	{
		// Token: 0x060004B1 RID: 1201 RVA: 0x00017EF1 File Offset: 0x000160F1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017F03 File Offset: 0x00016103
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read140_GetDataResponseOutHeaders();
		}
	}
}
