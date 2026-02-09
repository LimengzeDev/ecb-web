using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007E RID: 126
	public sealed class ArrayOfObjectSerializer121 : XmlSerializer1
	{
		// Token: 0x060002EF RID: 751 RVA: 0x00016655 File Offset: 0x00014855
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("reportResponse", "http://tempuri.org/");
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00016667 File Offset: 0x00014867
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read65_reportResponse();
		}
	}
}
