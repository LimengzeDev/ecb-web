using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000170 RID: 368
	public sealed class ArrayOfObjectSerializer363 : XmlSerializer1
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x00018E09 File Offset: 0x00017009
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00018E1B File Offset: 0x0001701B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read186_GetDataCountResponseOutHeaders();
		}
	}
}
