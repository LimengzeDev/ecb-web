using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B6 RID: 182
	public sealed class ArrayOfObjectSerializer177 : XmlSerializer1
	{
		// Token: 0x06000397 RID: 919 RVA: 0x00016F85 File Offset: 0x00015185
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPPwdResponse", "http://tempuri.org/");
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00016F97 File Offset: 0x00015197
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read93_UDPPwdResponse();
		}
	}
}
