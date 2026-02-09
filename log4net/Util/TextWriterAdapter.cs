using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x020000E1 RID: 225
	public abstract class TextWriterAdapter : TextWriter
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x0001A864 File Offset: 0x00019864
		protected TextWriterAdapter(TextWriter writer) : base(CultureInfo.InvariantCulture)
		{
			this.m_writer = writer;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0001A87C File Offset: 0x0001987C
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0001A894 File Offset: 0x00019894
		protected TextWriter Writer
		{
			get
			{
				return this.m_writer;
			}
			set
			{
				this.m_writer = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001A8A0 File Offset: 0x000198A0
		public override Encoding Encoding
		{
			get
			{
				return this.m_writer.Encoding;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001A8C0 File Offset: 0x000198C0
		public override IFormatProvider FormatProvider
		{
			get
			{
				return this.m_writer.FormatProvider;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001A8E0 File Offset: 0x000198E0
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0001A8FD File Offset: 0x000198FD
		public override string NewLine
		{
			get
			{
				return this.m_writer.NewLine;
			}
			set
			{
				this.m_writer.NewLine = value;
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001A90D File Offset: 0x0001990D
		public override void Close()
		{
			this.m_writer.Close();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001A91C File Offset: 0x0001991C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.m_writer).Dispose();
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001A940 File Offset: 0x00019940
		public override void Flush()
		{
			this.m_writer.Flush();
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001A94F File Offset: 0x0001994F
		public override void Write(char value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001A95F File Offset: 0x0001995F
		public override void Write(char[] buffer, int index, int count)
		{
			this.m_writer.Write(buffer, index, count);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001A971 File Offset: 0x00019971
		public override void Write(string value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x04000295 RID: 661
		private TextWriter m_writer;
	}
}
