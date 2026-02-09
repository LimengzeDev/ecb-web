using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000060 RID: 96
	public sealed class ArrayOfObjectSerializer91 : XmlSerializer1
	{
		// Token: 0x06000295 RID: 661 RVA: 0x00016169 File Offset: 0x00014369
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mtResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0001617B File Offset: 0x0001437B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read50_mtResponseOutHeaders();
		}
	}
}
