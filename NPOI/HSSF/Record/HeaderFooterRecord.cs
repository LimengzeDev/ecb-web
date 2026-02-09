using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026C RID: 620
	public class HeaderFooterRecord : StandardRecord
	{
		// Token: 0x0600171A RID: 5914 RVA: 0x000524AC File Offset: 0x000506AC
		public HeaderFooterRecord(byte[] data)
		{
			this._rawData = data;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000524BB File Offset: 0x000506BB
		public HeaderFooterRecord(RecordInputStream in1)
		{
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000524CF File Offset: 0x000506CF
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x000524DD File Offset: 0x000506DD
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x000524E7 File Offset: 0x000506E7
		public override short Sid
		{
			get
			{
				return 2204;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x000524F0 File Offset: 0x000506F0
		public byte[] Guid
		{
			get
			{
				byte[] array = new byte[16];
				Array.Copy(this._rawData, 12, array, 0, array.Length);
				return array;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x00052518 File Offset: 0x00050718
		public bool IsCurrentSheet
		{
			get
			{
				return Arrays.Equals(this.Guid, HeaderFooterRecord.BLANK_GUID);
			}
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x0005252C File Offset: 0x0005072C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[").Append("HEADERFOOTER").Append("] (0x");
			stringBuilder.Append(StringUtil.ToHexString(2204).ToUpper() + ")\n");
			stringBuilder.Append("  rawData=").Append(HexDump.ToHex(this._rawData)).Append("\n");
			stringBuilder.Append("[/").Append("HEADERFOOTER").Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x000525CB File Offset: 0x000507CB
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x04000D92 RID: 3474
		public const short sid = 2204;

		// Token: 0x04000D93 RID: 3475
		private static byte[] BLANK_GUID = new byte[16];

		// Token: 0x04000D94 RID: 3476
		private byte[] _rawData;
	}
}
