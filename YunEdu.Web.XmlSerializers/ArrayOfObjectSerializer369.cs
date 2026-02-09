using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000176 RID: 374
	public sealed class ArrayOfObjectSerializer369 : XmlSerializer1
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x00018F05 File Offset: 0x00017105
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00018F17 File Offset: 0x00017117
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read189_GetUserColumnToStrResponse();
		}
	}
}
