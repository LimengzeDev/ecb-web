using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B8 RID: 184
	public sealed class ArrayOfObjectSerializer179 : XmlSerializer1
	{
		// Token: 0x0600039D RID: 925 RVA: 0x00016FD9 File Offset: 0x000151D9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPPwdResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00016FEB File Offset: 0x000151EB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read94_UDPPwdResponseOutHeaders();
		}
	}
}
