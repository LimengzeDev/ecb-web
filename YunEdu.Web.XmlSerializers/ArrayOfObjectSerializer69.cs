using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004A RID: 74
	public sealed class ArrayOfObjectSerializer69 : XmlSerializer1
	{
		// Token: 0x06000253 RID: 595 RVA: 0x00015DCD File Offset: 0x00013FCD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("TestCodeResponse", "http://tempuri.org/");
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00015DDF File Offset: 0x00013FDF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read39_TestCodeResponse();
		}
	}
}
