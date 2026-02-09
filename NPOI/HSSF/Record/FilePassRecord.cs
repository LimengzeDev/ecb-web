using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000260 RID: 608
	public class FilePassRecord : StandardRecord
	{
		// Token: 0x0600166C RID: 5740 RVA: 0x00050980 File Offset: 0x0004EB80
		public FilePassRecord()
		{
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00050988 File Offset: 0x0004EB88
		public FilePassRecord(RecordInputStream in1)
		{
			this._encryptionType = in1.ReadUShort();
			switch (this._encryptionType)
			{
			case 0:
				throw new RecordFormatException("HSSF does not currently support XOR obfuscation");
			case 1:
				this._encryptionInfo = in1.ReadUShort();
				switch (this._encryptionInfo)
				{
				case 1:
					this._minorVersionNo = in1.ReadUShort();
					if (this._minorVersionNo != 1)
					{
						throw new RecordFormatException("Unexpected VersionInfo number for RC4Header " + this._minorVersionNo);
					}
					this._docId = FilePassRecord.Read(in1, 16);
					this._saltData = FilePassRecord.Read(in1, 16);
					this._saltHash = FilePassRecord.Read(in1, 16);
					return;
				case 2:
				case 3:
					throw new RecordFormatException("HSSF does not currently support CryptoAPI encryption");
				default:
					throw new RecordFormatException("Unknown encryption info " + this._encryptionInfo);
				}
				break;
			default:
				throw new RecordFormatException("Unknown encryption type " + this._encryptionType);
			}
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00050A90 File Offset: 0x0004EC90
		private static byte[] Read(RecordInputStream in1, int size)
		{
			byte[] array = new byte[size];
			in1.ReadFully(array);
			return array;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00050AAC File Offset: 0x0004ECAC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FILEPASS]\n");
			stringBuilder.Append("    .type = ").Append(HexDump.ShortToHex(this._encryptionType)).Append("\n");
			stringBuilder.Append("    .info = ").Append(HexDump.ShortToHex(this._encryptionInfo)).Append("\n");
			stringBuilder.Append("    .ver  = ").Append(HexDump.ShortToHex(this._minorVersionNo)).Append("\n");
			stringBuilder.Append("    .docId= ").Append(HexDump.ToHex(this._docId)).Append("\n");
			stringBuilder.Append("    .salt = ").Append(HexDump.ToHex(this._saltData)).Append("\n");
			stringBuilder.Append("    .hash = ").Append(HexDump.ToHex(this._saltHash)).Append("\n");
			stringBuilder.Append("[/FILEPASS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00050BC4 File Offset: 0x0004EDC4
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._encryptionType);
			out1.WriteShort(this._encryptionInfo);
			out1.WriteShort(this._minorVersionNo);
			out1.Write(this._docId);
			out1.Write(this._saltData);
			out1.Write(this._saltHash);
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x00050C19 File Offset: 0x0004EE19
		protected override int DataSize
		{
			get
			{
				return 54;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x00050C1D File Offset: 0x0004EE1D
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x00050C25 File Offset: 0x0004EE25
		public byte[] DocId
		{
			get
			{
				return this._docId;
			}
			set
			{
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x00050C27 File Offset: 0x0004EE27
		public byte[] SaltData
		{
			get
			{
				return this._saltData;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00050C2F File Offset: 0x0004EE2F
		public byte[] SaltHash
		{
			get
			{
				return this._saltHash;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x00050C37 File Offset: 0x0004EE37
		public override short Sid
		{
			get
			{
				return 47;
			}
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x00050C3B File Offset: 0x0004EE3B
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000D4D RID: 3405
		public const short sid = 47;

		// Token: 0x04000D4E RID: 3406
		private const int ENCRYPTION_XOR = 0;

		// Token: 0x04000D4F RID: 3407
		private const int ENCRYPTION_OTHER = 1;

		// Token: 0x04000D50 RID: 3408
		private const int ENCRYPTION_OTHER_RC4 = 1;

		// Token: 0x04000D51 RID: 3409
		private const int ENCRYPTION_OTHER_CAPI_2 = 2;

		// Token: 0x04000D52 RID: 3410
		private const int ENCRYPTION_OTHER_CAPI_3 = 3;

		// Token: 0x04000D53 RID: 3411
		private int _encryptionType;

		// Token: 0x04000D54 RID: 3412
		private int _encryptionInfo;

		// Token: 0x04000D55 RID: 3413
		private int _minorVersionNo;

		// Token: 0x04000D56 RID: 3414
		private byte[] _docId;

		// Token: 0x04000D57 RID: 3415
		private byte[] _saltData;

		// Token: 0x04000D58 RID: 3416
		private byte[] _saltHash;
	}
}
