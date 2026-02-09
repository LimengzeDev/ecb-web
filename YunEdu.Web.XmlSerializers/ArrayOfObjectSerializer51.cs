using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000038 RID: 56
	public sealed class ArrayOfObjectSerializer51 : XmlSerializer1
	{
		// Token: 0x0600021D RID: 541 RVA: 0x00015AD9 File Offset: 0x00013CD9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetStatusReportExExResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00015AEB File Offset: 0x00013CEB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read30_Item();
		}
	}
}
