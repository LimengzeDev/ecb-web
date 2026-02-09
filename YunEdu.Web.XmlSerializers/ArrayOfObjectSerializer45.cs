using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000032 RID: 50
	public sealed class ArrayOfObjectSerializer45 : XmlSerializer1
	{
		// Token: 0x0600020B RID: 523 RVA: 0x000159DD File Offset: 0x00013BDD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetSmsExExResponse", "http://tempuri.org/");
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000159EF File Offset: 0x00013BEF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read27_MongateCsGetSmsExExResponse();
		}
	}
}
