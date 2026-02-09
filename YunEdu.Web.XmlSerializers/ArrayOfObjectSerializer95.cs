using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000064 RID: 100
	public sealed class ArrayOfObjectSerializer95 : XmlSerializer1
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x00016211 File Offset: 0x00014411
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSendResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00016223 File Offset: 0x00014423
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read52_mdSmsSendResponseOutHeaders();
		}
	}
}
