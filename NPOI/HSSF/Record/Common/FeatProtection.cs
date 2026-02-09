using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Common
{
	// Token: 0x020000F0 RID: 240
	public class FeatProtection : SharedFeature
	{
		// Token: 0x0600060B RID: 1547 RVA: 0x000159EC File Offset: 0x00013BEC
		public FeatProtection()
		{
			this.securityDescriptor = new byte[0];
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00015A00 File Offset: 0x00013C00
		public FeatProtection(RecordInputStream in1)
		{
			this.fSD = in1.ReadInt();
			this.passwordVerifier = in1.ReadInt();
			this.title = StringUtil.ReadUnicodeString(in1);
			this.securityDescriptor = in1.ReadRemainder();
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00015A38 File Offset: 0x00013C38
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" [FEATURE PROTECTION]\n");
			stringBuilder.Append("   Self Relative = " + this.fSD);
			stringBuilder.Append("   Password Verifier = " + this.passwordVerifier);
			stringBuilder.Append("   Title = " + this.title);
			stringBuilder.Append("   Security Descriptor Size = " + this.securityDescriptor.Length);
			stringBuilder.Append(" [/FEATURE PROTECTION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00015AD6 File Offset: 0x00013CD6
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.fSD);
			out1.WriteInt(this.passwordVerifier);
			StringUtil.WriteUnicodeString(out1, this.title);
			out1.Write(this.securityDescriptor);
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015B08 File Offset: 0x00013D08
		public int DataSize
		{
			get
			{
				return 8 + StringUtil.GetEncodedSize(this.title) + this.securityDescriptor.Length;
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00015B20 File Offset: 0x00013D20
		public int GetPasswordVerifier()
		{
			return this.passwordVerifier;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00015B28 File Offset: 0x00013D28
		public void SetPasswordVerifier(int passwordVerifier)
		{
			this.passwordVerifier = passwordVerifier;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00015B31 File Offset: 0x00013D31
		public string GetTitle()
		{
			return this.title;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00015B39 File Offset: 0x00013D39
		public void SetTitle(string title)
		{
			this.title = title;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00015B42 File Offset: 0x00013D42
		public int GetFSD()
		{
			return this.fSD;
		}

		// Token: 0x04000424 RID: 1060
		public const long NO_SELF_RELATIVE_SECURITY_FEATURE = 0L;

		// Token: 0x04000425 RID: 1061
		public const long HAS_SELF_RELATIVE_SECURITY_FEATURE = 1L;

		// Token: 0x04000426 RID: 1062
		private int fSD;

		// Token: 0x04000427 RID: 1063
		private int passwordVerifier;

		// Token: 0x04000428 RID: 1064
		private string title;

		// Token: 0x04000429 RID: 1065
		private byte[] securityDescriptor;
	}
}
