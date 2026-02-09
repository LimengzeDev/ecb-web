using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000036 RID: 54
	public sealed class ArrayOfObjectSerializer49 : XmlSerializer1
	{
		// Token: 0x06000217 RID: 535 RVA: 0x00015A85 File Offset: 0x00013C85
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetStatusReportExExResponse", "http://tempuri.org/");
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00015A97 File Offset: 0x00013C97
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read29_Item();
		}
	}
}
