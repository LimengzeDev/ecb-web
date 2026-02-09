using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000020 RID: 32
	public sealed class ArrayOfObjectSerializer27 : XmlSerializer1
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x000156E9 File Offset: 0x000138E9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendFResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000156FB File Offset: 0x000138FB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read18_mdMmsSendFResponseOutHeaders();
		}
	}
}
