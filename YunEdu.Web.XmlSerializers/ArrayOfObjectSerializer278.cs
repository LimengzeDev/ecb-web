using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011B RID: 283
	public sealed class ArrayOfObjectSerializer278 : XmlSerializer1
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x00018014 File Offset: 0x00016214
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00018026 File Offset: 0x00016226
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write144_GetUserStatusInHeaders((object[])objectToSerialize);
		}
	}
}
