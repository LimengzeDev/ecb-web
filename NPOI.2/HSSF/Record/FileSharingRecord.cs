using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000CF RID: 207
	public class FileSharingRecord : Record
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
		public FileSharingRecord()
		{
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0000F5C0 File Offset: 0x0000D7C0
		public FileSharingRecord(RecordInputStream in1)
		{
			this.field_1_Readonly = in1.ReadShort();
			this.field_2_password = in1.ReadShort();
			int num = (int)in1.ReadShort();
			if (num > 0)
			{
				this.field_3_username_unicode_options = (byte)in1.ReadByte();
				this.field_3_username_value = in1.ReadCompressedUnicode(num);
				return;
			}
			this.field_3_username_value = "";
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000F61C File Offset: 0x0000D81C
		public static short HashPassword(string password)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(password);
			int num = 0;
			if (bytes.Length > 0)
			{
				int num2 = bytes.Length;
				while (num2-- > 0)
				{
					num = ((num >> 14 & 1) | (num << 1 & 32767));
					num ^= (int)bytes[num2];
				}
				num = ((num >> 14 & 1) | (num << 1 & 32767));
				num ^= bytes.Length;
				num ^= 52811;
			}
			return (short)num;
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0000F683 File Offset: 0x0000D883
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0000F68B File Offset: 0x0000D88B
		public short IsReadOnly
		{
			get
			{
				return this.field_1_Readonly;
			}
			set
			{
				this.field_1_Readonly = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0000F694 File Offset: 0x0000D894
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0000F69C File Offset: 0x0000D89C
		public short Password
		{
			get
			{
				return this.field_2_password;
			}
			set
			{
				this.field_2_password = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0000F6A5 File Offset: 0x0000D8A5
		public short UsernameLength
		{
			get
			{
				return (short)this.field_3_username_value.Length;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0000F6B3 File Offset: 0x0000D8B3
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0000F6BB File Offset: 0x0000D8BB
		public string Username
		{
			get
			{
				return this.field_3_username_value;
			}
			set
			{
				this.field_3_username_value = value;
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FILESHARING]\n");
			stringBuilder.Append("    .Readonly       = ").Append((this.IsReadOnly == 1) ? "true" : "false").Append("\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.Password)).Append("\n");
			stringBuilder.Append("    .username       = ").Append(this.Username).Append("\n");
			stringBuilder.Append("[/FILESHARING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0000F76C File Offset: 0x0000D96C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 91);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutShort(data, 4 + offset, this.IsReadOnly);
			LittleEndian.PutShort(data, 6 + offset, this.Password);
			LittleEndian.PutShort(data, 8 + offset, this.UsernameLength);
			if (this.UsernameLength > 0)
			{
				LittleEndian.PutByte(data, 10 + offset, (int)this.field_3_username_unicode_options);
				StringUtil.PutCompressedUnicode(this.Username, data, 11 + offset);
			}
			return this.RecordSize;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		public override int RecordSize
		{
			get
			{
				short usernameLength = this.UsernameLength;
				if (usernameLength < 1)
				{
					return 10;
				}
				return (int)(11 + usernameLength);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0000F80F File Offset: 0x0000DA0F
		public override short Sid
		{
			get
			{
				return 91;
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0000F814 File Offset: 0x0000DA14
		public override object Clone()
		{
			return new FileSharingRecord
			{
				IsReadOnly = this.field_1_Readonly,
				Password = this.field_2_password,
				Username = this.field_3_username_value
			};
		}

		// Token: 0x040002F3 RID: 755
		public const short sid = 91;

		// Token: 0x040002F4 RID: 756
		private short field_1_Readonly;

		// Token: 0x040002F5 RID: 757
		private short field_2_password;

		// Token: 0x040002F6 RID: 758
		private byte field_3_username_unicode_options;

		// Token: 0x040002F7 RID: 759
		private string field_3_username_value;
	}
}
