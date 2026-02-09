using System;
using System.IO;
using System.Text;

namespace HtmlAgilityPack
{
	// Token: 0x02000022 RID: 34
	public class MixedCodeDocument
	{
		// Token: 0x060001CE RID: 462 RVA: 0x000116E0 File Offset: 0x0000F8E0
		public MixedCodeDocument()
		{
			this._codefragments = new MixedCodeDocumentFragmentList(this);
			this._textfragments = new MixedCodeDocumentFragmentList(this);
			this._fragments = new MixedCodeDocumentFragmentList(this);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00011750 File Offset: 0x0000F950
		public string Code
		{
			get
			{
				string text = "";
				int num = 0;
				foreach (MixedCodeDocumentFragment mixedCodeDocumentFragment in this._fragments)
				{
					switch (mixedCodeDocumentFragment._type)
					{
					case MixedCodeDocumentFragmentType.Code:
						text = text + ((MixedCodeDocumentCodeFragment)mixedCodeDocumentFragment).Code + "\n";
						break;
					case MixedCodeDocumentFragmentType.Text:
						text = text + this.TokenResponseWrite + string.Format(this.TokenTextBlock, num) + "\n";
						num++;
						break;
					}
				}
				return text;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00011804 File Offset: 0x0000FA04
		public MixedCodeDocumentFragmentList CodeFragments
		{
			get
			{
				return this._codefragments;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0001180C File Offset: 0x0000FA0C
		public MixedCodeDocumentFragmentList Fragments
		{
			get
			{
				return this._fragments;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00011814 File Offset: 0x0000FA14
		public Encoding StreamEncoding
		{
			get
			{
				return this._streamencoding;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0001181C File Offset: 0x0000FA1C
		public MixedCodeDocumentFragmentList TextFragments
		{
			get
			{
				return this._textfragments;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00011824 File Offset: 0x0000FA24
		public MixedCodeDocumentCodeFragment CreateCodeFragment()
		{
			return (MixedCodeDocumentCodeFragment)this.CreateFragment(MixedCodeDocumentFragmentType.Code);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00011832 File Offset: 0x0000FA32
		public MixedCodeDocumentTextFragment CreateTextFragment()
		{
			return (MixedCodeDocumentTextFragment)this.CreateFragment(MixedCodeDocumentFragmentType.Text);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00011840 File Offset: 0x0000FA40
		public void Load(Stream stream)
		{
			this.Load(new StreamReader(stream));
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001184E File Offset: 0x0000FA4E
		public void Load(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0001185D File Offset: 0x0000FA5D
		public void Load(Stream stream, Encoding encoding)
		{
			this.Load(new StreamReader(stream, encoding));
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001186C File Offset: 0x0000FA6C
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001187C File Offset: 0x0000FA7C
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0001188E File Offset: 0x0000FA8E
		public void Load(string path)
		{
			this.Load(new StreamReader(path));
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001189C File Offset: 0x0000FA9C
		public void Load(string path, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(path, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000118AB File Offset: 0x0000FAAB
		public void Load(string path, Encoding encoding)
		{
			this.Load(new StreamReader(path, encoding));
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000118BA File Offset: 0x0000FABA
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(path, encoding, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000118CA File Offset: 0x0000FACA
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(path, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000118DC File Offset: 0x0000FADC
		public void Load(TextReader reader)
		{
			this._codefragments.Clear();
			this._textfragments.Clear();
			StreamReader streamReader = reader as StreamReader;
			if (streamReader != null)
			{
				this._streamencoding = streamReader.CurrentEncoding;
			}
			this._text = reader.ReadToEnd();
			reader.Close();
			this.Parse();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001192D File Offset: 0x0000FB2D
		public void LoadHtml(string html)
		{
			this.Load(new StringReader(html));
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001193C File Offset: 0x0000FB3C
		public void Save(Stream outStream)
		{
			StreamWriter writer = new StreamWriter(outStream, this.GetOutEncoding());
			this.Save(writer);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00011960 File Offset: 0x0000FB60
		public void Save(Stream outStream, Encoding encoding)
		{
			StreamWriter writer = new StreamWriter(outStream, encoding);
			this.Save(writer);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001197C File Offset: 0x0000FB7C
		public void Save(string filename)
		{
			StreamWriter writer = new StreamWriter(filename, false, this.GetOutEncoding());
			this.Save(writer);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000119A0 File Offset: 0x0000FBA0
		public void Save(string filename, Encoding encoding)
		{
			StreamWriter writer = new StreamWriter(filename, false, encoding);
			this.Save(writer);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000119BD File Offset: 0x0000FBBD
		public void Save(StreamWriter writer)
		{
			this.Save(writer);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000119C6 File Offset: 0x0000FBC6
		public void Save(TextWriter writer)
		{
			writer.Flush();
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000119D0 File Offset: 0x0000FBD0
		internal MixedCodeDocumentFragment CreateFragment(MixedCodeDocumentFragmentType type)
		{
			switch (type)
			{
			case MixedCodeDocumentFragmentType.Code:
				return new MixedCodeDocumentCodeFragment(this);
			case MixedCodeDocumentFragmentType.Text:
				return new MixedCodeDocumentTextFragment(this);
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00011A02 File Offset: 0x0000FC02
		internal Encoding GetOutEncoding()
		{
			if (this._streamencoding != null)
			{
				return this._streamencoding;
			}
			return Encoding.Default;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00011A18 File Offset: 0x0000FC18
		private void IncrementPosition()
		{
			this._index++;
			if (this._c == 10)
			{
				this._lineposition = 1;
				this._line++;
				return;
			}
			this._lineposition++;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00011A58 File Offset: 0x0000FC58
		private void Parse()
		{
			this._state = MixedCodeDocument.ParseState.Text;
			this._index = 0;
			this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Text);
			while (this._index < this._text.Length)
			{
				this._c = (int)this._text[this._index];
				this.IncrementPosition();
				switch (this._state)
				{
				case MixedCodeDocument.ParseState.Text:
					if (this._index + this.TokenCodeStart.Length < this._text.Length && this._text.Substring(this._index - 1, this.TokenCodeStart.Length) == this.TokenCodeStart)
					{
						this._state = MixedCodeDocument.ParseState.Code;
						this._currentfragment.Length = this._index - 1 - this._currentfragment.Index;
						this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Code);
						this.SetPosition();
					}
					break;
				case MixedCodeDocument.ParseState.Code:
					if (this._index + this.TokenCodeEnd.Length < this._text.Length && this._text.Substring(this._index - 1, this.TokenCodeEnd.Length) == this.TokenCodeEnd)
					{
						this._state = MixedCodeDocument.ParseState.Text;
						this._currentfragment.Length = this._index + this.TokenCodeEnd.Length - this._currentfragment.Index;
						this._index += this.TokenCodeEnd.Length;
						this._lineposition += this.TokenCodeEnd.Length;
						this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Text);
						this.SetPosition();
					}
					break;
				}
			}
			this._currentfragment.Length = this._index - this._currentfragment.Index;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00011C40 File Offset: 0x0000FE40
		private void SetPosition()
		{
			this._currentfragment.Line = this._line;
			this._currentfragment._lineposition = this._lineposition;
			this._currentfragment.Index = this._index - 1;
			this._currentfragment.Length = 0;
		}

		// Token: 0x040000B1 RID: 177
		private int _c;

		// Token: 0x040000B2 RID: 178
		internal MixedCodeDocumentFragmentList _codefragments;

		// Token: 0x040000B3 RID: 179
		private MixedCodeDocumentFragment _currentfragment;

		// Token: 0x040000B4 RID: 180
		internal MixedCodeDocumentFragmentList _fragments;

		// Token: 0x040000B5 RID: 181
		private int _index;

		// Token: 0x040000B6 RID: 182
		private int _line;

		// Token: 0x040000B7 RID: 183
		private int _lineposition;

		// Token: 0x040000B8 RID: 184
		private MixedCodeDocument.ParseState _state;

		// Token: 0x040000B9 RID: 185
		private Encoding _streamencoding;

		// Token: 0x040000BA RID: 186
		internal string _text;

		// Token: 0x040000BB RID: 187
		internal MixedCodeDocumentFragmentList _textfragments;

		// Token: 0x040000BC RID: 188
		public string TokenCodeEnd = "%>";

		// Token: 0x040000BD RID: 189
		public string TokenCodeStart = "<%";

		// Token: 0x040000BE RID: 190
		public string TokenDirective = "@";

		// Token: 0x040000BF RID: 191
		public string TokenResponseWrite = "Response.Write ";

		// Token: 0x040000C0 RID: 192
		private string TokenTextBlock = "TextBlock({0})";

		// Token: 0x02000023 RID: 35
		private enum ParseState
		{
			// Token: 0x040000C2 RID: 194
			Text,
			// Token: 0x040000C3 RID: 195
			Code
		}
	}
}
