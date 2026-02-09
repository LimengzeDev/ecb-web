using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006A RID: 106
	public sealed class ArrayOfObjectSerializer101 : XmlSerializer1
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0001630D File Offset: 0x0001450D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_DESResponse", "http://tempuri.org/");
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001631F File Offset: 0x0001451F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read55_mdSmsSend_DESResponse();
		}
	}
}
