using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DB RID: 219
	public sealed class ArrayOfObjectSerializer214 : XmlSerializer1
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x00017594 File Offset: 0x00015794
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000175A6 File Offset: 0x000157A6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write112_GetAddInfomationCountInHeaders((object[])objectToSerialize);
		}
	}
}
