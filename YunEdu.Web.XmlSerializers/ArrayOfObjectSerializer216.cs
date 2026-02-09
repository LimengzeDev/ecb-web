using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DD RID: 221
	public sealed class ArrayOfObjectSerializer216 : XmlSerializer1
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x000175E8 File Offset: 0x000157E8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCount", "http://www.jxteacher.com/");
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000175FA File Offset: 0x000157FA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write113_GetSexCount((object[])objectToSerialize);
		}
	}
}
