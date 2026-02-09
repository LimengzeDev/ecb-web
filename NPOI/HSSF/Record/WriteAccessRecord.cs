using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CF RID: 719
	public class WriteAccessRecord : StandardRecord
	{
		// Token: 0x06001B9F RID: 7071 RVA: 0x00060D34 File Offset: 0x0005EF34
		static WriteAccessRecord()
		{
			Arrays.Fill(WriteAccessRecord.PADDING, 32);
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x00060D4E File Offset: 0x0005EF4E
		public WriteAccessRecord()
		{
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00060D64 File Offset: 0x0005EF64
		public WriteAccessRecord(RecordInputStream in1)
		{
			if (in1.Remaining > 112)
			{
				throw new RecordFormatException(string.Concat(new object[]
				{
					"Expected data size (",
					112,
					") but got (",
					in1.Remaining,
					")"
				}));
			}
			int num = in1.ReadUShort();
			int num2 = in1.ReadUByte();
			if (num > 112 || (num2 & 254) != 0)
			{
				byte[] array = new byte[3 + in1.Remaining];
				LittleEndian.PutUShort(array, 0, num);
				LittleEndian.PutByte(array, 2, num2);
				in1.ReadFully(array, 3, array.Length - 3);
				char[] array2 = new char[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = (char)array[i];
				}
				string text = new string(array2);
				this.Username = text.Trim();
				return;
			}
			string text2;
			if ((num2 & 1) == 0)
			{
				text2 = StringUtil.ReadCompressedUnicode(in1, num);
			}
			else
			{
				text2 = StringUtil.ReadUnicodeLE(in1, num);
			}
			this.field_1_username = text2.Trim();
			for (int j = in1.Remaining; j > 0; j--)
			{
				in1.ReadUByte();
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x00060E98 File Offset: 0x0005F098
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x00060EA0 File Offset: 0x0005F0A0
		public string Username
		{
			get
			{
				return this.field_1_username;
			}
			set
			{
				bool flag = StringUtil.HasMultibyte(value);
				int num = 3 + this.Username.Length * (flag ? 2 : 1);
				int num2 = 112 - num;
				if (num2 < 0)
				{
					throw new ArgumentException("Name is too long: " + value);
				}
				this.field_1_username = value;
			}
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x00060EEC File Offset: 0x0005F0EC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WriteACCESS]\n");
			stringBuilder.Append("    .name            = ").Append(this.field_1_username).Append("\n");
			stringBuilder.Append("[/WriteACCESS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x00060F40 File Offset: 0x0005F140
		public override void Serialize(ILittleEndianOutput out1)
		{
			string username = this.Username;
			bool flag = StringUtil.HasMultibyte(username);
			out1.WriteShort(username.Length);
			out1.WriteByte(flag ? 1 : 0);
			if (flag)
			{
				StringUtil.PutUnicodeLE(username, out1);
			}
			else
			{
				StringUtil.PutCompressedUnicode(username, out1);
			}
			int num = 3 + username.Length * (flag ? 2 : 1);
			int len = 112 - num;
			out1.Write(WriteAccessRecord.PADDING, 0, len);
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00060FAA File Offset: 0x0005F1AA
		protected override int DataSize
		{
			get
			{
				return 112;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x00060FAE File Offset: 0x0005F1AE
		public override short Sid
		{
			get
			{
				return 92;
			}
		}

		// Token: 0x04000FF5 RID: 4085
		public const short sid = 92;

		// Token: 0x04000FF6 RID: 4086
		private const byte PAD_CHAR = 32;

		// Token: 0x04000FF7 RID: 4087
		private const int DATA_SIZE = 112;

		// Token: 0x04000FF8 RID: 4088
		private string field_1_username = string.Empty;

		// Token: 0x04000FF9 RID: 4089
		private static byte[] PADDING = new byte[112];
	}
}
