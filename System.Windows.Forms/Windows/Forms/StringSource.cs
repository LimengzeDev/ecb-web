using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace System.Windows.Forms
{
	// Token: 0x0200036F RID: 879
	internal class StringSource : IEnumString
	{
		// Token: 0x06003733 RID: 14131 RVA: 0x000F9E9C File Offset: 0x000F809C
		public StringSource(string[] strings)
		{
			Array.Clear(strings, 0, this.size);
			if (strings != null)
			{
				this.strings = strings;
			}
			this.current = 0;
			this.size = ((strings == null) ? 0 : strings.Length);
			Guid guid = typeof(UnsafeNativeMethods.IAutoComplete2).GUID;
			object obj = UnsafeNativeMethods.CoCreateInstance(ref StringSource.autoCompleteClsid, null, 1, ref guid);
			this.autoCompleteObject2 = (UnsafeNativeMethods.IAutoComplete2)obj;
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x000F9F08 File Offset: 0x000F8108
		public bool Bind(HandleRef edit, int options)
		{
			bool result = false;
			if (this.autoCompleteObject2 != null)
			{
				try
				{
					this.autoCompleteObject2.SetOptions(options);
					this.autoCompleteObject2.Init(edit, this, null, null);
					result = true;
				}
				catch
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x000F9F58 File Offset: 0x000F8158
		public void ReleaseAutoComplete()
		{
			if (this.autoCompleteObject2 != null)
			{
				Marshal.ReleaseComObject(this.autoCompleteObject2);
				this.autoCompleteObject2 = null;
			}
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x000F9F78 File Offset: 0x000F8178
		public void RefreshList(string[] newSource)
		{
			Array.Clear(this.strings, 0, this.size);
			if (this.strings != null)
			{
				this.strings = newSource;
			}
			this.current = 0;
			this.size = ((this.strings == null) ? 0 : this.strings.Length);
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x000F9FC6 File Offset: 0x000F81C6
		void IEnumString.Clone(out IEnumString ppenum)
		{
			ppenum = new StringSource(this.strings);
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x000F9FD8 File Offset: 0x000F81D8
		int IEnumString.Next(int celt, string[] rgelt, IntPtr pceltFetched)
		{
			if (celt < 0)
			{
				return -2147024809;
			}
			int num = 0;
			while (this.current < this.size && celt > 0)
			{
				rgelt[num] = this.strings[this.current];
				this.current++;
				num++;
				celt--;
			}
			if (pceltFetched != IntPtr.Zero)
			{
				Marshal.WriteInt32(pceltFetched, num);
			}
			if (celt != 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x000FA046 File Offset: 0x000F8246
		void IEnumString.Reset()
		{
			this.current = 0;
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x000FA04F File Offset: 0x000F824F
		int IEnumString.Skip(int celt)
		{
			this.current += celt;
			if (this.current >= this.size)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04002202 RID: 8706
		private string[] strings;

		// Token: 0x04002203 RID: 8707
		private int current;

		// Token: 0x04002204 RID: 8708
		private int size;

		// Token: 0x04002205 RID: 8709
		private UnsafeNativeMethods.IAutoComplete2 autoCompleteObject2;

		// Token: 0x04002206 RID: 8710
		private static Guid autoCompleteClsid = new Guid("{00BB2763-6A77-11D0-A535-00C04FD7D062}");
	}
}
