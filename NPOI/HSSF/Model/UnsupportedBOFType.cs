using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000195 RID: 405
	public class UnsupportedBOFType : RecordFormatException
	{
		// Token: 0x06000CA1 RID: 3233 RVA: 0x00030CAD File Offset: 0x0002EEAD
		public UnsupportedBOFType(BOFRecordType type) : base("BOF not of a supported type, found " + type)
		{
			this.type = type;
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00030CCC File Offset: 0x0002EECC
		public BOFRecordType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x040007FB RID: 2043
		private BOFRecordType type;
	}
}
