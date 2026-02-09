using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C8 RID: 200
	public sealed class ArrayOfObjectSerializer195 : XmlSerializer1
	{
		// Token: 0x060003CD RID: 973 RVA: 0x00017279 File Offset: 0x00015479
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSExResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001728B File Offset: 0x0001548B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read102_RECSMSExResponseOutHeaders();
		}
	}
}
