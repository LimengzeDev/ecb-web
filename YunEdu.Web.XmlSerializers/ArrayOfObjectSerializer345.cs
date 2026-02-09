using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015E RID: 350
	public sealed class ArrayOfObjectSerializer345 : XmlSerializer1
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x00018B15 File Offset: 0x00016D15
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00018B27 File Offset: 0x00016D27
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read177_GetTeacherInfomationResponse();
		}
	}
}
