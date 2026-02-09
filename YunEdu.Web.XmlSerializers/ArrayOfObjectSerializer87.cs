using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005C RID: 92
	public sealed class ArrayOfObjectSerializer87 : XmlSerializer1
	{
		// Token: 0x06000289 RID: 649 RVA: 0x000160C1 File Offset: 0x000142C1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetGaoDuanResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000160D3 File Offset: 0x000142D3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read48_GetGaoDuanResponseOutHeaders();
		}
	}
}
