using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001E RID: 30
	public sealed class ArrayOfObjectSerializer25 : XmlSerializer1
	{
		// Token: 0x060001CF RID: 463 RVA: 0x00015695 File Offset: 0x00013895
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendFResponse", "http://tempuri.org/");
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000156A7 File Offset: 0x000138A7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read17_mdMmsSendFResponse();
		}
	}
}
