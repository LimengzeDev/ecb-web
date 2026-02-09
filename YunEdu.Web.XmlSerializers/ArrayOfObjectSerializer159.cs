using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A4 RID: 164
	public sealed class ArrayOfObjectSerializer159 : XmlSerializer1
	{
		// Token: 0x06000361 RID: 865 RVA: 0x00016C91 File Offset: 0x00014E91
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UnRegisterResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00016CA3 File Offset: 0x00014EA3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read84_UnRegisterResponseOutHeaders();
		}
	}
}
