using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F8 RID: 248
	public sealed class ArrayOfObjectSerializer243 : XmlSerializer1
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00017A59 File Offset: 0x00015C59
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00017A6B File Offset: 0x00015C6B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read126_Item();
		}
	}
}
