using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001C RID: 28
	public sealed class ArrayOfObjectSerializer23 : XmlSerializer1
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x00015641 File Offset: 0x00013841
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_uexResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00015653 File Offset: 0x00013853
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read16_Item();
		}
	}
}
