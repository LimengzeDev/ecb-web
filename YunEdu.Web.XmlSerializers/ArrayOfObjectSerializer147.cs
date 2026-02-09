using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000098 RID: 152
	public sealed class ArrayOfObjectSerializer147 : XmlSerializer1
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00016A99 File Offset: 0x00014C99
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMS_RResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00016AAB File Offset: 0x00014CAB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read78_SendSMS_RResponseOutHeaders();
		}
	}
}
