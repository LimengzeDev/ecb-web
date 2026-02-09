using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002A RID: 42
	public sealed class ArrayOfObjectSerializer37 : XmlSerializer1
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x0001588D File Offset: 0x00013A8D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsReceiveResponse", "http://tempuri.org/");
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0001589F File Offset: 0x00013A9F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read23_mdMmsReceiveResponse();
		}
	}
}
