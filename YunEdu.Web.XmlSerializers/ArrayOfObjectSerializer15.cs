using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000014 RID: 20
	public sealed class ArrayOfObjectSerializer15 : XmlSerializer1
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x000154F1 File Offset: 0x000136F1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00015503 File Offset: 0x00013703
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read12_mdMmsSendResponseOutHeaders();
		}
	}
}
