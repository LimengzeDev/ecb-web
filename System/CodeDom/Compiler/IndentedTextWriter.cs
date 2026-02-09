using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200067F RID: 1663
	public class IndentedTextWriter : TextWriter
	{
		// Token: 0x06003D36 RID: 15670 RVA: 0x000FB163 File Offset: 0x000F9363
		public IndentedTextWriter(TextWriter writer) : this(writer, "    ")
		{
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x000FB171 File Offset: 0x000F9371
		public IndentedTextWriter(TextWriter writer, string tabString) : base(CultureInfo.InvariantCulture)
		{
			this.writer = writer;
			this.tabString = tabString;
			this.indentLevel = 0;
			this.tabsPending = false;
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x000FB19A File Offset: 0x000F939A
		public override Encoding Encoding
		{
			get
			{
				return this.writer.Encoding;
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003D39 RID: 15673 RVA: 0x000FB1A7 File Offset: 0x000F93A7
		// (set) Token: 0x06003D3A RID: 15674 RVA: 0x000FB1B4 File Offset: 0x000F93B4
		public override string NewLine
		{
			get
			{
				return this.writer.NewLine;
			}
			set
			{
				this.writer.NewLine = value;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003D3B RID: 15675 RVA: 0x000FB1C2 File Offset: 0x000F93C2
		// (set) Token: 0x06003D3C RID: 15676 RVA: 0x000FB1CA File Offset: 0x000F93CA
		public int Indent
		{
			get
			{
				return this.indentLevel;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.indentLevel = value;
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x000FB1DA File Offset: 0x000F93DA
		public TextWriter InnerWriter
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003D3E RID: 15678 RVA: 0x000FB1E2 File Offset: 0x000F93E2
		internal string TabString
		{
			get
			{
				return this.tabString;
			}
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000FB1EA File Offset: 0x000F93EA
		public override void Close()
		{
			this.writer.Close();
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000FB1F7 File Offset: 0x000F93F7
		public override void Flush()
		{
			this.writer.Flush();
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000FB204 File Offset: 0x000F9404
		protected virtual void OutputTabs()
		{
			if (this.tabsPending)
			{
				for (int i = 0; i < this.indentLevel; i++)
				{
					this.writer.Write(this.tabString);
				}
				this.tabsPending = false;
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000FB242 File Offset: 0x000F9442
		public override void Write(string s)
		{
			this.OutputTabs();
			this.writer.Write(s);
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000FB256 File Offset: 0x000F9456
		public override void Write(bool value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000FB26A File Offset: 0x000F946A
		public override void Write(char value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000FB27E File Offset: 0x000F947E
		public override void Write(char[] buffer)
		{
			this.OutputTabs();
			this.writer.Write(buffer);
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000FB292 File Offset: 0x000F9492
		public override void Write(char[] buffer, int index, int count)
		{
			this.OutputTabs();
			this.writer.Write(buffer, index, count);
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000FB2A8 File Offset: 0x000F94A8
		public override void Write(double value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000FB2BC File Offset: 0x000F94BC
		public override void Write(float value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000FB2D0 File Offset: 0x000F94D0
		public override void Write(int value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000FB2E4 File Offset: 0x000F94E4
		public override void Write(long value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x000FB2F8 File Offset: 0x000F94F8
		public override void Write(object value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000FB30C File Offset: 0x000F950C
		public override void Write(string format, object arg0)
		{
			this.OutputTabs();
			this.writer.Write(format, arg0);
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x000FB321 File Offset: 0x000F9521
		public override void Write(string format, object arg0, object arg1)
		{
			this.OutputTabs();
			this.writer.Write(format, arg0, arg1);
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x000FB337 File Offset: 0x000F9537
		public override void Write(string format, params object[] arg)
		{
			this.OutputTabs();
			this.writer.Write(format, arg);
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000FB34C File Offset: 0x000F954C
		public void WriteLineNoTabs(string s)
		{
			this.writer.WriteLine(s);
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000FB35A File Offset: 0x000F955A
		public override void WriteLine(string s)
		{
			this.OutputTabs();
			this.writer.WriteLine(s);
			this.tabsPending = true;
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000FB375 File Offset: 0x000F9575
		public override void WriteLine()
		{
			this.OutputTabs();
			this.writer.WriteLine();
			this.tabsPending = true;
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x000FB38F File Offset: 0x000F958F
		public override void WriteLine(bool value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x000FB3AA File Offset: 0x000F95AA
		public override void WriteLine(char value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x000FB3C5 File Offset: 0x000F95C5
		public override void WriteLine(char[] buffer)
		{
			this.OutputTabs();
			this.writer.WriteLine(buffer);
			this.tabsPending = true;
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000FB3E0 File Offset: 0x000F95E0
		public override void WriteLine(char[] buffer, int index, int count)
		{
			this.OutputTabs();
			this.writer.WriteLine(buffer, index, count);
			this.tabsPending = true;
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x000FB3FD File Offset: 0x000F95FD
		public override void WriteLine(double value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x000FB418 File Offset: 0x000F9618
		public override void WriteLine(float value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x000FB433 File Offset: 0x000F9633
		public override void WriteLine(int value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x000FB44E File Offset: 0x000F964E
		public override void WriteLine(long value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x000FB469 File Offset: 0x000F9669
		public override void WriteLine(object value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x000FB484 File Offset: 0x000F9684
		public override void WriteLine(string format, object arg0)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg0);
			this.tabsPending = true;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x000FB4A0 File Offset: 0x000F96A0
		public override void WriteLine(string format, object arg0, object arg1)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg0, arg1);
			this.tabsPending = true;
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x000FB4BD File Offset: 0x000F96BD
		public override void WriteLine(string format, params object[] arg)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg);
			this.tabsPending = true;
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x000FB4D9 File Offset: 0x000F96D9
		[CLSCompliant(false)]
		public override void WriteLine(uint value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x000FB4F4 File Offset: 0x000F96F4
		internal void InternalOutputTabs()
		{
			for (int i = 0; i < this.indentLevel; i++)
			{
				this.writer.Write(this.tabString);
			}
		}

		// Token: 0x04002C96 RID: 11414
		private TextWriter writer;

		// Token: 0x04002C97 RID: 11415
		private int indentLevel;

		// Token: 0x04002C98 RID: 11416
		private bool tabsPending;

		// Token: 0x04002C99 RID: 11417
		private string tabString;

		// Token: 0x04002C9A RID: 11418
		public const string DefaultTabString = "    ";
	}
}
