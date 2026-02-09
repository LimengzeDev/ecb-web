using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000072 RID: 114
	public sealed class ArrayOfObjectSerializer109 : XmlSerializer1
	{
		// Token: 0x060002CB RID: 715 RVA: 0x0001645D File Offset: 0x0001465D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_gResponse", "http://tempuri.org/");
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0001646F File Offset: 0x0001466F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read59_mdSmsSend_gResponse();
		}
	}
}
