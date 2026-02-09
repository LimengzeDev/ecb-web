using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000068 RID: 104
	public sealed class ArrayOfObjectSerializer99 : XmlSerializer1
	{
		// Token: 0x060002AD RID: 685 RVA: 0x000162B9 File Offset: 0x000144B9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_uResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000162CB File Offset: 0x000144CB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read54_mdSmsSend_uResponseOutHeaders();
		}
	}
}
