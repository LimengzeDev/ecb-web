using System;
using System.Text;

namespace System.Net
{
	// Token: 0x02000184 RID: 388
	internal class HostHeaderString
	{
		// Token: 0x06000E60 RID: 3680 RVA: 0x0004B526 File Offset: 0x00049726
		internal HostHeaderString()
		{
			this.Init(null);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0004B535 File Offset: 0x00049735
		internal HostHeaderString(string s)
		{
			this.Init(s);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0004B544 File Offset: 0x00049744
		private void Init(string s)
		{
			this.m_String = s;
			this.m_Converted = false;
			this.m_Bytes = null;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0004B55C File Offset: 0x0004975C
		private void Convert()
		{
			if (this.m_String != null && !this.m_Converted)
			{
				this.m_Bytes = Encoding.Default.GetBytes(this.m_String);
				string @string = Encoding.Default.GetString(this.m_Bytes);
				if (string.Compare(this.m_String, @string, StringComparison.Ordinal) != 0)
				{
					this.m_Bytes = Encoding.UTF8.GetBytes(this.m_String);
				}
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x0004B5C5 File Offset: 0x000497C5
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x0004B5CD File Offset: 0x000497CD
		internal string String
		{
			get
			{
				return this.m_String;
			}
			set
			{
				this.Init(value);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0004B5D6 File Offset: 0x000497D6
		internal int ByteCount
		{
			get
			{
				this.Convert();
				return this.m_Bytes.Length;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0004B5E6 File Offset: 0x000497E6
		internal byte[] Bytes
		{
			get
			{
				this.Convert();
				return this.m_Bytes;
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0004B5F4 File Offset: 0x000497F4
		internal void Copy(byte[] destBytes, int destByteIndex)
		{
			this.Convert();
			Array.Copy(this.m_Bytes, 0, destBytes, destByteIndex, this.m_Bytes.Length);
		}

		// Token: 0x04001258 RID: 4696
		private bool m_Converted;

		// Token: 0x04001259 RID: 4697
		private string m_String;

		// Token: 0x0400125A RID: 4698
		private byte[] m_Bytes;
	}
}
