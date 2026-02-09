using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000080 RID: 128
	public sealed class ArrayOfObjectSerializer123 : XmlSerializer1
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x000166A9 File Offset: 0x000148A9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("reportResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000166BB File Offset: 0x000148BB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read66_reportResponseOutHeaders();
		}
	}
}
