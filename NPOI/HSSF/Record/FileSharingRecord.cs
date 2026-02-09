using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000261 RID: 609
	public class FileSharingRecord : StandardRecord
	{
		// Token: 0x06001678 RID: 5752 RVA: 0x00050C3E File Offset: 0x0004EE3E
		public FileSharingRecord()
		{
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x00050C48 File Offset: 0x0004EE48
		public FileSharingRecord(RecordInputStream in1)
		{
			this.field_1_Readonly = in1.ReadShort();
			this.field_2_password = in1.ReadShort();
			int num = (int)in1.ReadShort();
			if (num > 0)
			{
				this.field_3_username_unicode_options = (byte)in1.ReadByte();
				this.field_3_username_value = in1.ReadCompressedUnicode(num);
				if (this.field_3_username_value == null)
				{
					this.field_3_username_value = "";
					return;
				}
			}
			else
			{
				this.field_3_username_value = "";
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00050CB8 File Offset: 0x0004EEB8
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

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x00050D1F File Offset: 0x0004EF1F
		// (set) Token: 0x0600167C RID: 5756 RVA: 0x00050D27 File Offset: 0x0004EF27
		public short ReadOnly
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

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600167D RID: 5757 RVA: 0x00050D30 File Offset: 0x0004EF30
		// (set) Token: 0x0600167E RID: 5758 RVA: 0x00050D38 File Offset: 0x0004EF38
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

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x00050D41 File Offset: 0x0004EF41
		// (set) Token: 0x06001680 RID: 5760 RVA: 0x00050D49 File Offset: 0x0004EF49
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

		// Token: 0x06001681 RID: 5761 RVA: 0x00050D54 File Offset: 0x0004EF54
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FILESHARING]\n");
			stringBuilder.Append("    .Readonly       = ").Append((this.ReadOnly == 1) ? "true" : "false").Append("\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.Password)).Append("\n");
			stringBuilder.Append("    .username       = ").Append(this.Username).Append("\n");
			stringBuilder.Append("[/FILESHARING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00050DFC File Offset: 0x0004EFFC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.ReadOnly);
			out1.WriteShort((int)this.Password);
			out1.WriteShort(this.field_3_username_value.Length);
			if (this.field_3_username_value.Length > 0)
			{
				out1.WriteByte((int)this.field_3_username_unicode_options);
				StringUtil.PutCompressedUnicode(this.Username, out1);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001683 RID: 5763 RVA: 0x00050E58 File Offset: 0x0004F058
		protected override int DataSize
		{
			get
			{
				int length = this.field_3_username_value.Length;
				if (length < 1)
				{
					return 6;
				}
				return 7 + length;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00050E7A File Offset: 0x0004F07A
		public override short Sid
		{
			get
			{
				return 91;
			}
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00050E80 File Offset: 0x0004F080
		public override object Clone()
		{
			return new FileSharingRecord
			{
				ReadOnly = this.field_1_Readonly,
				Password = this.field_2_password,
				Username = this.field_3_username_value
			};
		}

		// Token: 0x04000D59 RID: 3417
		public const short sid = 91;

		// Token: 0x04000D5A RID: 3418
		private short field_1_Readonly;

		// Token: 0x04000D5B RID: 3419
		private short field_2_password;

		// Token: 0x04000D5C RID: 3420
		private byte field_3_username_unicode_options;

		// Token: 0x04000D5D RID: 3421
		private string field_3_username_value;
	}
}
