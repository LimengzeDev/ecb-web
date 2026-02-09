using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E8 RID: 232
	public sealed class ArrayOfObjectSerializer227 : XmlSerializer1
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x000177B9 File Offset: 0x000159B9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000177CB File Offset: 0x000159CB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read118_Item();
		}
	}
}
