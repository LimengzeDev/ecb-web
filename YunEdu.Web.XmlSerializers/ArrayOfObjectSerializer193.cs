using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C6 RID: 198
	public sealed class ArrayOfObjectSerializer193 : XmlSerializer1
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00017225 File Offset: 0x00015425
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSExResponse", "http://tempuri.org/");
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00017237 File Offset: 0x00015437
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read101_RECSMSExResponse();
		}
	}
}
