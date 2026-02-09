using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CE RID: 206
	public sealed class ArrayOfObjectSerializer201 : XmlSerializer1
	{
		// Token: 0x060003DF RID: 991 RVA: 0x00017375 File Offset: 0x00015575
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSEx_UTF8Response", "http://tempuri.org/");
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00017387 File Offset: 0x00015587
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read105_RECSMSEx_UTF8Response();
		}
	}
}
