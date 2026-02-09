using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000105 RID: 261
	public sealed class ArrayOfObjectSerializer256 : XmlSerializer1
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x00017C78 File Offset: 0x00015E78
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomation", "http://www.jxteacher.com/");
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00017C8A File Offset: 0x00015E8A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write133_GetTeacherInfomation((object[])objectToSerialize);
		}
	}
}
