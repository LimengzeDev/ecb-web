using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013D RID: 317
	public sealed class ArrayOfObjectSerializer312 : XmlSerializer1
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x000185A8 File Offset: 0x000167A8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCount", "http://www.jxteacher.com/");
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000185BA File Offset: 0x000167BA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write161_GetSubjectCount((object[])objectToSerialize);
		}
	}
}
