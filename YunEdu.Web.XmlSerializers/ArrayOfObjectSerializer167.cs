using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AC RID: 172
	public sealed class ArrayOfObjectSerializer167 : XmlSerializer1
	{
		// Token: 0x06000379 RID: 889 RVA: 0x00016DE1 File Offset: 0x00014FE1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetBalanceResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00016DF3 File Offset: 0x00014FF3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read88_GetBalanceResponseOutHeaders();
		}
	}
}
