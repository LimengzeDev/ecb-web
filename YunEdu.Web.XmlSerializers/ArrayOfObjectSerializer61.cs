using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000042 RID: 66
	public sealed class ArrayOfObjectSerializer61 : XmlSerializer1
	{
		// Token: 0x0600023B RID: 571 RVA: 0x00015C7D File Offset: 0x00013E7D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetFlagResponse", "http://tempuri.org/");
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00015C8F File Offset: 0x00013E8F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read35_GetFlagResponse();
		}
	}
}
