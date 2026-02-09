using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000066 RID: 102
	public sealed class ArrayOfObjectSerializer97 : XmlSerializer1
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00016265 File Offset: 0x00014465
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_uResponse", "http://tempuri.org/");
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00016277 File Offset: 0x00014477
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read53_mdSmsSend_uResponse();
		}
	}
}
