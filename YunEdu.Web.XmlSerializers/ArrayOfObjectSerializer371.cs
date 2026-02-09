using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000178 RID: 376
	public sealed class ArrayOfObjectSerializer371 : XmlSerializer1
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x00018F59 File Offset: 0x00017159
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00018F6B File Offset: 0x0001716B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read190_Item();
		}
	}
}
