using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000028 RID: 40
	public sealed class ArrayOfObjectSerializer35 : XmlSerializer1
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00015839 File Offset: 0x00013A39
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdFaxSendResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0001584B File Offset: 0x00013A4B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read22_mdFaxSendResponseOutHeaders();
		}
	}
}
