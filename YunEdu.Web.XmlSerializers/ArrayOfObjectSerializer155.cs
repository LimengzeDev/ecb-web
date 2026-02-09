using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A0 RID: 160
	public sealed class ArrayOfObjectSerializer155 : XmlSerializer1
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00016BE9 File Offset: 0x00014DE9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSEx_RResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00016BFB File Offset: 0x00014DFB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read82_SendSMSEx_RResponseOutHeaders();
		}
	}
}
