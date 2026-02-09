using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000231 RID: 561
	public class EscherClientDataRecord : EscherRecord
	{
		// Token: 0x0600148D RID: 5261 RVA: 0x00037684 File Offset: 0x00035884
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int sourceIndex = offset + 8;
			this.remainingData = new byte[num];
			Array.Copy(data, sourceIndex, this.remainingData, 0, num);
			return 8 + num;
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000376BC File Offset: 0x000358BC
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, this.remainingData.Length);
			Array.Copy(this.remainingData, 0, data, offset + 8, this.remainingData.Length);
			int num = offset + 8 + this.remainingData.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x00037751 File Offset: 0x00035951
		public override int RecordSize
		{
			get
			{
				return 8 + ((this.remainingData == null) ? 0 : this.remainingData.Length);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x00037768 File Offset: 0x00035968
		public override short RecordId
		{
			get
			{
				return -4079;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x0003776F File Offset: 0x0003596F
		public override string RecordName
		{
			get
			{
				return "ClientData";
			}
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00037778 File Offset: 0x00035978
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
				memoryStream.ToString();
			}
			catch (Exception)
			{
			}
			return string.Concat(new string[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4079),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine
			});
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x00037818 File Offset: 0x00035A18
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x00037820 File Offset: 0x00035A20
		public byte[] RemainingData
		{
			get
			{
				return this.remainingData;
			}
			set
			{
				this.remainingData = value;
			}
		}

		// Token: 0x04000924 RID: 2340
		public const short RECORD_ID = -4079;

		// Token: 0x04000925 RID: 2341
		public const string RECORD_DESCRIPTION = "MsofbtClientData";

		// Token: 0x04000926 RID: 2342
		private byte[] remainingData;
	}
}
