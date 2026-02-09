using System;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Common
{
	// Token: 0x02000008 RID: 8
	internal struct DBVersion
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00003183 File Offset: 0x00002183
		public DBVersion(string s, int major, int minor, int build)
		{
			this.major = major;
			this.minor = minor;
			this.build = build;
			this.srcString = s;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000031A2 File Offset: 0x000021A2
		public int Major
		{
			get
			{
				return this.major;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000031AA File Offset: 0x000021AA
		public int Minor
		{
			get
			{
				return this.minor;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000031B2 File Offset: 0x000021B2
		public int Build
		{
			get
			{
				return this.build;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000031BC File Offset: 0x000021BC
		public static DBVersion Parse(string versionString)
		{
			int num = 0;
			int num2 = versionString.IndexOf('.', num);
			if (num2 == -1)
			{
				throw new MySqlException(Resources.BadVersionFormat);
			}
			string value = versionString.Substring(num, num2 - num).Trim();
			int num3 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			num = num2 + 1;
			num2 = versionString.IndexOf('.', num);
			if (num2 == -1)
			{
				throw new MySqlException(Resources.BadVersionFormat);
			}
			value = versionString.Substring(num, num2 - num).Trim();
			int num4 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			num = num2 + 1;
			int num5 = num;
			while (num5 < versionString.Length && char.IsDigit(versionString, num5))
			{
				num5++;
			}
			value = versionString.Substring(num, num5 - num).Trim();
			int num6 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			return new DBVersion(versionString, num3, num4, num6);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003286 File Offset: 0x00002286
		public bool isAtLeast(int majorNum, int minorNum, int buildNum)
		{
			return this.major > majorNum || (this.major == majorNum && this.minor > minorNum) || (this.major == majorNum && this.minor == minorNum && this.build >= buildNum);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000032C5 File Offset: 0x000022C5
		public override string ToString()
		{
			return this.srcString;
		}

		// Token: 0x04000037 RID: 55
		private int major;

		// Token: 0x04000038 RID: 56
		private int minor;

		// Token: 0x04000039 RID: 57
		private int build;

		// Token: 0x0400003A RID: 58
		private string srcString;
	}
}
