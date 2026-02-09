using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000129 RID: 297
	public sealed class ArrayOfObjectSerializer292 : XmlSerializer1
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x00018260 File Offset: 0x00016460
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00018272 File Offset: 0x00016472
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write151_GetUserCount((object[])objectToSerialize);
		}
	}
}
