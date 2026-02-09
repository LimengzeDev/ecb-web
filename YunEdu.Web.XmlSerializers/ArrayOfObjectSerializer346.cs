using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015F RID: 351
	public sealed class ArrayOfObjectSerializer346 : XmlSerializer1
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x00018B3C File Offset: 0x00016D3C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00018B4E File Offset: 0x00016D4E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write178_GetTeacherInfomationInHeaders((object[])objectToSerialize);
		}
	}
}
