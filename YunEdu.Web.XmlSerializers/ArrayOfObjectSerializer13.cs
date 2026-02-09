using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000012 RID: 18
	public sealed class ArrayOfObjectSerializer13 : XmlSerializer1
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0001549D File Offset: 0x0001369D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendResponse", "http://tempuri.org/");
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000154AF File Offset: 0x000136AF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read11_mdMmsSendResponse();
		}
	}
}
