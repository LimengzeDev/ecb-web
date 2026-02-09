using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015D RID: 349
	public sealed class ArrayOfObjectSerializer344 : XmlSerializer1
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x00018AE8 File Offset: 0x00016CE8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomation", "http://www.jxteacher.com/");
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00018AFA File Offset: 0x00016CFA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write177_GetTeacherInfomation((object[])objectToSerialize);
		}
	}
}
