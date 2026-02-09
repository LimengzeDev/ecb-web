using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000140 RID: 320
	public sealed class ArrayOfObjectSerializer315 : XmlSerializer1
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x00018629 File Offset: 0x00016829
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001863B File Offset: 0x0001683B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read162_Item();
		}
	}
}
