using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000078 RID: 120
	public sealed class ArrayOfObjectSerializer115 : XmlSerializer1
	{
		// Token: 0x060002DD RID: 733 RVA: 0x00016559 File Offset: 0x00014759
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("moResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001656B File Offset: 0x0001476B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read62_moResponseOutHeaders();
		}
	}
}
