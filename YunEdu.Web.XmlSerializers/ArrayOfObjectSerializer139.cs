using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000090 RID: 144
	public sealed class ArrayOfObjectSerializer139 : XmlSerializer1
	{
		// Token: 0x06000325 RID: 805 RVA: 0x00016949 File Offset: 0x00014B49
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("balanceResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0001695B File Offset: 0x00014B5B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read74_balanceResponseOutHeaders();
		}
	}
}
