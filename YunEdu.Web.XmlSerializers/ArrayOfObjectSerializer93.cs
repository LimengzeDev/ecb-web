using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000062 RID: 98
	public sealed class ArrayOfObjectSerializer93 : XmlSerializer1
	{
		// Token: 0x0600029B RID: 667 RVA: 0x000161BD File Offset: 0x000143BD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSendResponse", "http://tempuri.org/");
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000161CF File Offset: 0x000143CF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read51_mdSmsSendResponse();
		}
	}
}
