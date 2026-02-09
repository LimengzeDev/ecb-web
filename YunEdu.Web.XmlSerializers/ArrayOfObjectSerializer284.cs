using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000121 RID: 289
	public sealed class ArrayOfObjectSerializer284 : XmlSerializer1
	{
		// Token: 0x060004D8 RID: 1240 RVA: 0x00018110 File Offset: 0x00016310
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00018122 File Offset: 0x00016322
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write147_GetSchoolCount((object[])objectToSerialize);
		}
	}
}
