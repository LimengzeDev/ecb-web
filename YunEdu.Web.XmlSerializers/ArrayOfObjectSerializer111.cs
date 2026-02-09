using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000074 RID: 116
	public sealed class ArrayOfObjectSerializer111 : XmlSerializer1
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x000164B1 File Offset: 0x000146B1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_gResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000164C3 File Offset: 0x000146C3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read60_mdSmsSend_gResponseOutHeaders();
		}
	}
}
