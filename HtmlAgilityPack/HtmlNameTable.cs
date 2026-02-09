using System;
using System.Xml;

namespace HtmlAgilityPack
{
	// Token: 0x0200000E RID: 14
	internal class HtmlNameTable : XmlNameTable
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x000064B6 File Offset: 0x000046B6
		public override string Add(string array)
		{
			return this._nametable.Add(array);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000064C4 File Offset: 0x000046C4
		public override string Add(char[] array, int offset, int length)
		{
			return this._nametable.Add(array, offset, length);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000064D4 File Offset: 0x000046D4
		public override string Get(string array)
		{
			return this._nametable.Get(array);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000064E2 File Offset: 0x000046E2
		public override string Get(char[] array, int offset, int length)
		{
			return this._nametable.Get(array, offset, length);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000064F4 File Offset: 0x000046F4
		internal string GetOrAdd(string array)
		{
			string text = this.Get(array);
			if (text == null)
			{
				return this.Add(array);
			}
			return text;
		}

		// Token: 0x04000046 RID: 70
		private NameTable _nametable = new NameTable();
	}
}
