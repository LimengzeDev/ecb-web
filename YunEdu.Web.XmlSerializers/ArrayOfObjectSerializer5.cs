using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000A RID: 10
	public sealed class ArrayOfObjectSerializer5 : XmlSerializer1
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0001534D File Offset: 0x0001354D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("fileMTResponse", "http://tempuri.org/");
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0001535F File Offset: 0x0001355F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read7_fileMTResponse();
		}
	}
}
