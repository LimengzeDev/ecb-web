using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000D0 RID: 208
	public class FilePassRecord : StandardRecord
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x0000F84C File Offset: 0x0000DA4C
		public FilePassRecord()
		{
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0000F854 File Offset: 0x0000DA54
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

		// Token: 0x060006C0 RID: 1728 RVA: 0x0000F95C File Offset: 0x0000DB5C
		private static byte[] Read(RecordInputStream in1, int size)
		{
			byte[] array = new byte[size];
			in1.ReadFully(array);
			return array;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0000F978 File Offset: 0x0000DB78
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

		// Token: 0x060006C2 RID: 1730 RVA: 0x0000FA90 File Offset: 0x0000DC90
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this._encryptionType);
			out1.WriteShort(this._encryptionInfo);
			out1.WriteShort(this._minorVersionNo);
			out1.Write(this._docId);
			out1.Write(this._saltData);
			out1.Write(this._saltHash);
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0000FAE5 File Offset: 0x0000DCE5
		protected override int DataSize
		{
			get
			{
				return 54;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0000FAE9 File Offset: 0x0000DCE9
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0000FAF1 File Offset: 0x0000DCF1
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

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0000FAF3 File Offset: 0x0000DCF3
		public byte[] SaltData
		{
			get
			{
				return this._saltData;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0000FAFB File Offset: 0x0000DCFB
		public byte[] SaltHash
		{
			get
			{
				return this._saltHash;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0000FB03 File Offset: 0x0000DD03
		public override short Sid
		{
			get
			{
				return 47;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0000FB07 File Offset: 0x0000DD07
		public new object Clone()
		{
			return this;
		}

		// Token: 0x040002F8 RID: 760
		public const short sid = 47;

		// Token: 0x040002F9 RID: 761
		private const int ENCRYPTION_XOR = 0;

		// Token: 0x040002FA RID: 762
		private const int ENCRYPTION_OTHER = 1;

		// Token: 0x040002FB RID: 763
		private const int ENCRYPTION_OTHER_RC4 = 1;

		// Token: 0x040002FC RID: 764
		private const int ENCRYPTION_OTHER_CAPI_2 = 2;

		// Token: 0x040002FD RID: 765
		private const int ENCRYPTION_OTHER_CAPI_3 = 3;

		// Token: 0x040002FE RID: 766
		private int _encryptionType;

		// Token: 0x040002FF RID: 767
		private int _encryptionInfo;

		// Token: 0x04000300 RID: 768
		private int _minorVersionNo;

		// Token: 0x04000301 RID: 769
		private byte[] _docId;

		// Token: 0x04000302 RID: 770
		private byte[] _saltData;

		// Token: 0x04000303 RID: 771
		private byte[] _saltHash;
	}
}
