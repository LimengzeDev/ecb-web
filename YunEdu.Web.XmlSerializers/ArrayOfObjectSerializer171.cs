using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B0 RID: 176
	public sealed class ArrayOfObjectSerializer171 : XmlSerializer1
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00016E89 File Offset: 0x00015089
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatusResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00016E9B File Offset: 0x0001509B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read90_GetStatusResponseOutHeaders();
		}
	}
}
