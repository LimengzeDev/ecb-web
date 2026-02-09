using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000088 RID: 136
	public sealed class ArrayOfObjectSerializer131 : XmlSerializer1
	{
		// Token: 0x0600030D RID: 781 RVA: 0x000167F9 File Offset: 0x000149F9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2DESResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0001680B File Offset: 0x00014A0B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read70_report2DESResponseOutHeaders();
		}
	}
}
