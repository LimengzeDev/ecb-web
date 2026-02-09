using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000108 RID: 264
	public sealed class ArrayOfObjectSerializer259 : XmlSerializer1
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x00017CF9 File Offset: 0x00015EF9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00017D0B File Offset: 0x00015F0B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read134_Item();
		}
	}
}
