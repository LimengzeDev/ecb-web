using System;
using System.IO;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000476 RID: 1142
	public class OOXMLFactory<T>
	{
		// Token: 0x06002CFB RID: 11515 RVA: 0x000765E2 File Offset: 0x000747E2
		public OOXMLFactory()
		{
			this.serializerObj = new XmlSerializer(typeof(T));
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x00076600 File Offset: 0x00074800
		public T Parse(Stream stream)
		{
			T result = (T)((object)this.serializerObj.Deserialize(stream));
			stream.Close();
			return result;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x00076626 File Offset: 0x00074826
		public T Create()
		{
			return (T)((object)Activator.CreateInstance(typeof(T)));
		}

		// Token: 0x04001CB3 RID: 7347
		private XmlSerializer serializerObj;
	}
}
