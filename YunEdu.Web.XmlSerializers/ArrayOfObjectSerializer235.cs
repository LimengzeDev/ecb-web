using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F0 RID: 240
	public sealed class ArrayOfObjectSerializer235 : XmlSerializer1
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x00017909 File Offset: 0x00015B09
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001791B File Offset: 0x00015B1B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read122_CheckTeacherResponseOutHeaders();
		}
	}
}
