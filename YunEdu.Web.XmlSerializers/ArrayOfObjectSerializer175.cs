using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B4 RID: 180
	public sealed class ArrayOfObjectSerializer175 : XmlSerializer1
	{
		// Token: 0x06000391 RID: 913 RVA: 0x00016F31 File Offset: 0x00015131
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCodeResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00016F43 File Offset: 0x00015143
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read92_GetCodeResponseOutHeaders();
		}
	}
}
