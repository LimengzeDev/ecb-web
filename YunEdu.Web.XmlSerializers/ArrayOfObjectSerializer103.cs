using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006C RID: 108
	public sealed class ArrayOfObjectSerializer103 : XmlSerializer1
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x00016361 File Offset: 0x00014561
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_DESResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00016373 File Offset: 0x00014573
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read56_Item();
		}
	}
}
