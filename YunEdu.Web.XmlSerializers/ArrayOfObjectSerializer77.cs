using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000052 RID: 82
	public sealed class ArrayOfObjectSerializer77 : XmlSerializer1
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00015F1D File Offset: 0x0001411D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfo2Response", "http://tempuri.org/");
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00015F2F File Offset: 0x0001412F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read43_GetAllInfo2Response();
		}
	}
}
