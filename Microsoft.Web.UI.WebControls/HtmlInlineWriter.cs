using System;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000012 RID: 18
	internal class HtmlInlineWriter : Html32TextWriter
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000048EC File Offset: 0x000038EC
		public HtmlInlineWriter(HtmlTextWriter writer) : base(writer)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004908 File Offset: 0x00003908
		public HtmlInlineWriter(HtmlTextWriter writer, string tabString) : base(writer, tabString)
		{
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00004924 File Offset: 0x00003924
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00004938 File Offset: 0x00003938
		public virtual bool AllowNewLine
		{
			get
			{
				return this._AllowNewLine;
			}
			set
			{
				this._AllowNewLine = value;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000494C File Offset: 0x0000394C
		public override void WriteLine()
		{
			if (this.AllowNewLine)
			{
				base.WriteLine();
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004968 File Offset: 0x00003968
		public override void WriteLine(bool b)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(b);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004984 File Offset: 0x00003984
		public override void WriteLine(char ch)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(ch);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000049A0 File Offset: 0x000039A0
		public override void WriteLine(char[] ch)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(ch);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000049BC File Offset: 0x000039BC
		public override void WriteLine(decimal d)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(d);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000049D8 File Offset: 0x000039D8
		public override void WriteLine(double d)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(d);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000049F4 File Offset: 0x000039F4
		public override void WriteLine(int i)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(i);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004A10 File Offset: 0x00003A10
		public override void WriteLine(long l)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(l);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004A2C File Offset: 0x00003A2C
		public override void WriteLine(object obj)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(obj);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004A48 File Offset: 0x00003A48
		public override void WriteLine(float f)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(f);
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004A64 File Offset: 0x00003A64
		public override void WriteLine(string s)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(s);
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004A80 File Offset: 0x00003A80
		public override void WriteLine(uint i)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(i);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004A9C File Offset: 0x00003A9C
		public override void WriteLine(ulong l)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(l);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004AB8 File Offset: 0x00003AB8
		public override void WriteLine(string s, object obj)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(s, obj);
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004AD8 File Offset: 0x00003AD8
		public override void WriteLine(string s, object[] obj)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(s, obj);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004AF8 File Offset: 0x00003AF8
		public override void WriteLine(char[] ch, int i, int n)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(ch, i, n);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004B18 File Offset: 0x00003B18
		public override void WriteLine(string s, object o1, object o2)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(s, o1, o2);
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004B38 File Offset: 0x00003B38
		public override void WriteLine(string s, object o1, object o2, object o3)
		{
			if (this.AllowNewLine)
			{
				base.WriteLine(s, o1, o2, o3);
			}
		}

		// Token: 0x0400002D RID: 45
		private bool _AllowNewLine = false;
	}
}
