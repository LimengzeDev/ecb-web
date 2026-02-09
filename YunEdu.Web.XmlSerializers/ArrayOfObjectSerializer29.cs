using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000022 RID: 34
	public sealed class ArrayOfObjectSerializer29 : XmlSerializer1
	{
		// Token: 0x060001DB RID: 475 RVA: 0x0001573D File Offset: 0x0001393D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdAudioSendResponse", "http://tempuri.org/");
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001574F File Offset: 0x0001394F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read19_mdAudioSendResponse();
		}
	}
}
