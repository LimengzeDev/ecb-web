using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006E RID: 110
	public sealed class ArrayOfObjectSerializer105 : XmlSerializer1
	{
		// Token: 0x060002BF RID: 703 RVA: 0x000163B5 File Offset: 0x000145B5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_AESResponse", "http://tempuri.org/");
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000163C7 File Offset: 0x000145C7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read57_mdSmsSend_AESResponse();
		}
	}
}
