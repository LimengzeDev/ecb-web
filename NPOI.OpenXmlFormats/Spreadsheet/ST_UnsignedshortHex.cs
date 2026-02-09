using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A8 RID: 1192
	public class ST_UnsignedshortHex
	{
		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x00078035 File Offset: 0x00076235
		// (set) Token: 0x06002E83 RID: 11907 RVA: 0x0007803D File Offset: 0x0007623D
		public string StringValue
		{
			get
			{
				return this.stringValueField;
			}
			set
			{
				this.stringValueField = value;
			}
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x00078046 File Offset: 0x00076246
		public byte[] ToBytes()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001E13 RID: 7699
		private string stringValueField;
	}
}
