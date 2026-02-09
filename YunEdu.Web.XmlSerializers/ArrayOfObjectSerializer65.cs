using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000046 RID: 70
	public sealed class ArrayOfObjectSerializer65 : XmlSerializer1
	{
		// Token: 0x06000247 RID: 583 RVA: 0x00015D25 File Offset: 0x00013F25
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SMSTestResponse", "http://tempuri.org/");
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00015D37 File Offset: 0x00013F37
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read37_SMSTestResponse();
		}
	}
}
