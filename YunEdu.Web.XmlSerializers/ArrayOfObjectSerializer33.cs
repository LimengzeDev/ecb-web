using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000026 RID: 38
	public sealed class ArrayOfObjectSerializer33 : XmlSerializer1
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x000157E5 File Offset: 0x000139E5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdFaxSendResponse", "http://tempuri.org/");
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000157F7 File Offset: 0x000139F7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read21_mdFaxSendResponse();
		}
	}
}
