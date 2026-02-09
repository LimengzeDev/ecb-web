using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C4 RID: 196
	public sealed class ArrayOfObjectSerializer191 : XmlSerializer1
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x000171D1 File Offset: 0x000153D1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000171E3 File Offset: 0x000153E3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read100_RECSMSResponseOutHeaders();
		}
	}
}
