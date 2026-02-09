using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003E RID: 62
	public sealed class ArrayOfObjectSerializer57 : XmlSerializer1
	{
		// Token: 0x0600022F RID: 559 RVA: 0x00015BD5 File Offset: 0x00013DD5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RegisterResponse", "http://tempuri.org/");
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00015BE7 File Offset: 0x00013DE7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read33_RegisterResponse();
		}
	}
}
