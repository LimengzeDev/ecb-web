using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000160 RID: 352
	public sealed class ArrayOfObjectSerializer347 : XmlSerializer1
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00018B69 File Offset: 0x00016D69
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00018B7B File Offset: 0x00016D7B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read178_Item();
		}
	}
}
