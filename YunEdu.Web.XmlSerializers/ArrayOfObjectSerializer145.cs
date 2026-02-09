using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000096 RID: 150
	public sealed class ArrayOfObjectSerializer145 : XmlSerializer1
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00016A45 File Offset: 0x00014C45
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMS_RResponse", "http://tempuri.org/");
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00016A57 File Offset: 0x00014C57
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read77_SendSMS_RResponse();
		}
	}
}
