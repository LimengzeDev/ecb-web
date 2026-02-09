using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003A RID: 58
	public sealed class ArrayOfObjectSerializer53 : XmlSerializer1
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00015B2D File Offset: 0x00013D2D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("bianliangResponse", "http://tempuri.org/");
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00015B3F File Offset: 0x00013D3F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read31_bianliangResponse();
		}
	}
}
