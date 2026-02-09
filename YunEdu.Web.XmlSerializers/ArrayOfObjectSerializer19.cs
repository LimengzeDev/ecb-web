using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000018 RID: 24
	public sealed class ArrayOfObjectSerializer19 : XmlSerializer1
	{
		// Token: 0x060001BD RID: 445 RVA: 0x00015599 File Offset: 0x00013799
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_exResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000155AB File Offset: 0x000137AB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read14_mdMmsSend_exResponseOutHeaders();
		}
	}
}
