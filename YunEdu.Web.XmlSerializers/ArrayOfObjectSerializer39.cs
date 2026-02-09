using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002C RID: 44
	public sealed class ArrayOfObjectSerializer39 : XmlSerializer1
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x000158E1 File Offset: 0x00013AE1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsReceiveResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000158F3 File Offset: 0x00013AF3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read24_mdMmsReceiveResponseOutHeaders();
		}
	}
}
