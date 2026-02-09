using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000107 RID: 263
	public sealed class ArrayOfObjectSerializer258 : XmlSerializer1
	{
		// Token: 0x0600048A RID: 1162 RVA: 0x00017CCC File Offset: 0x00015ECC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00017CDE File Offset: 0x00015EDE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write134_GetTeacherInfomationInHeaders((object[])objectToSerialize);
		}
	}
}
