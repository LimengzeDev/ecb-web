using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000070 RID: 112
	public sealed class ArrayOfObjectSerializer107 : XmlSerializer1
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x00016409 File Offset: 0x00014609
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_AESResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0001641B File Offset: 0x0001461B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read58_Item();
		}
	}
}
