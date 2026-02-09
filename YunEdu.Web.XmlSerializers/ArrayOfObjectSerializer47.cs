using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000034 RID: 52
	public sealed class ArrayOfObjectSerializer47 : XmlSerializer1
	{
		// Token: 0x06000211 RID: 529 RVA: 0x00015A31 File Offset: 0x00013C31
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetSmsExExResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00015A43 File Offset: 0x00013C43
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read28_Item();
		}
	}
}
