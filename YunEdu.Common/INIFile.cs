using System;
using System.Runtime.InteropServices;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x0200002E RID: 46
	public class INIFile
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00010588 File Offset: 0x0000F588
		public INIFile(string INIPath)
		{
			this.path = INIPath;
		}

		// Token: 0x06000190 RID: 400
		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		// Token: 0x06000191 RID: 401
		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

		// Token: 0x06000192 RID: 402
		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string defVal, byte[] retVal, int size, string filePath);

		// Token: 0x06000193 RID: 403 RVA: 0x00010599 File Offset: 0x0000F599
		public void IniWriteValue(string Section, string Key, string Value)
		{
			INIFile.WritePrivateProfileString(Section, Key, Value, this.path);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000105AC File Offset: 0x0000F5AC
		public string IniReadValue(string Section, string Key)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			int privateProfileString = INIFile.GetPrivateProfileString(Section, Key, "", stringBuilder, 255, this.path);
			return stringBuilder.ToString();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000105E8 File Offset: 0x0000F5E8
		public byte[] IniReadValues(string section, string key)
		{
			byte[] array = new byte[255];
			int privateProfileString = INIFile.GetPrivateProfileString(section, key, "", array, 255, this.path);
			return array;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0001061F File Offset: 0x0000F61F
		public void ClearAllSection()
		{
			this.IniWriteValue(null, null, null);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0001062C File Offset: 0x0000F62C
		public void ClearSection(string Section)
		{
			this.IniWriteValue(Section, null, null);
		}

		// Token: 0x0400008C RID: 140
		public string path;
	}
}
