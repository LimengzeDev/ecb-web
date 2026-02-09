using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000050 RID: 80
	public sealed class ArrayOfObjectSerializer75 : XmlSerializer1
	{
		// Token: 0x06000265 RID: 613 RVA: 0x00015EC9 File Offset: 0x000140C9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfoResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00015EDB File Offset: 0x000140DB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read42_GetAllInfoResponseOutHeaders();
		}
	}
}
