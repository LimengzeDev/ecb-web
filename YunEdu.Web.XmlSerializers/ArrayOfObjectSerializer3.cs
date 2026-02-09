using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000008 RID: 8
	public sealed class ArrayOfObjectSerializer3 : XmlSerializer1
	{
		// Token: 0x0600018D RID: 397 RVA: 0x000152F9 File Offset: 0x000134F9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("gxmtResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001530B File Offset: 0x0001350B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read6_gxmtResponseOutHeaders();
		}
	}
}
