using System;
using System.IO;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Extractor
{
	// Token: 0x0200001E RID: 30
	public class OldExcelExtractor
	{
		// Token: 0x0600009C RID: 156 RVA: 0x000040A8 File Offset: 0x000022A8
		public OldExcelExtractor(Stream input)
		{
			BufferedStream bufferedStream = new BufferedStream(input, 8);
			if (NPOIFSFileSystem.HasPOIFSHeader(bufferedStream))
			{
				this.Open(new NPOIFSFileSystem(bufferedStream));
				return;
			}
			this.Open(bufferedStream);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000040E0 File Offset: 0x000022E0
		public OldExcelExtractor(FileInfo f)
		{
			try
			{
				this.Open(new NPOIFSFileSystem(f, true));
			}
			catch (OldExcelFormatException)
			{
				this.Open(new FileStream(f.FullName, FileMode.Open, FileAccess.Read));
			}
			catch (NotOLE2FileException)
			{
				this.Open(new FileStream(f.FullName, FileMode.Open, FileAccess.Read));
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000414C File Offset: 0x0000234C
		public OldExcelExtractor(NPOIFSFileSystem fs)
		{
			this.Open(fs);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000415B File Offset: 0x0000235B
		public OldExcelExtractor(DirectoryNode directory)
		{
			this.Open(directory);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000416A File Offset: 0x0000236A
		private void Open(Stream biffStream)
		{
			this.streamInput = biffStream;
			this.ris = new RecordInputStream(biffStream);
			this.Prepare();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004185 File Offset: 0x00002385
		private void Open(NPOIFSFileSystem fs)
		{
			this.fsInput = fs;
			this.Open(fs.Root);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000419C File Offset: 0x0000239C
		private void Open(DirectoryNode directory)
		{
			DocumentNode documentNode = (DocumentNode)directory.GetEntry("Book");
			if (documentNode == null)
			{
				throw new IOException("No Excel 5/95 Book stream found");
			}
			this.ris = new RecordInputStream(directory.CreateDocumentInputStream(documentNode));
			this.Prepare();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000041E0 File Offset: 0x000023E0
		public static void main(string[] args)
		{
			if (args.Length < 1)
			{
				Console.WriteLine("Use:");
				Console.WriteLine("   OldExcelExtractor <filename>");
				return;
			}
			OldExcelExtractor oldExcelExtractor = new OldExcelExtractor(new FileInfo(args[0]));
			Console.WriteLine(oldExcelExtractor.Text);
			oldExcelExtractor.Close();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004228 File Offset: 0x00002428
		private void Prepare()
		{
			if (!this.ris.HasNextRecord)
			{
				throw new ArgumentException("File Contains no records!");
			}
			this.ris.NextRecord();
			int sid = (int)this.ris.Sid;
			int num = sid;
			if (num <= 521)
			{
				if (num == 9)
				{
					this.biffVersion = 2;
					goto IL_94;
				}
				if (num == 521)
				{
					this.biffVersion = 3;
					goto IL_94;
				}
			}
			else
			{
				if (num == 1033)
				{
					this.biffVersion = 4;
					goto IL_94;
				}
				if (num == 2057)
				{
					this.biffVersion = 5;
					goto IL_94;
				}
			}
			throw new ArgumentException("File does not begin with a BOF, found sid of " + sid);
			IL_94:
			BOFRecord bofrecord = new BOFRecord(this.ris);
			this.fileType = (int)bofrecord.Type;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000042E1 File Offset: 0x000024E1
		public int BiffVersion
		{
			get
			{
				return this.biffVersion;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000042E9 File Offset: 0x000024E9
		public int FileType
		{
			get
			{
				return this.fileType;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000042F4 File Offset: 0x000024F4
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				CodepageRecord codePage = null;
				while (this.ris.HasNextRecord)
				{
					int nextSid = this.ris.GetNextSid();
					this.ris.NextRecord();
					int num = nextSid;
					if (num <= 133)
					{
						switch (num)
						{
						case 4:
							break;
						case 5:
							goto IL_1DA;
						case 6:
							goto IL_15A;
						case 7:
							goto IL_109;
						default:
						{
							if (num == 66)
							{
								codePage = new CodepageRecord(this.ris);
								continue;
							}
							if (num != 133)
							{
								goto IL_1DA;
							}
							OldSheetRecord oldSheetRecord = new OldSheetRecord(this.ris);
							oldSheetRecord.SetCodePage(codePage);
							stringBuilder.Append("Sheet: ");
							stringBuilder.Append(oldSheetRecord.Sheetname);
							stringBuilder.Append('\n');
							continue;
						}
						}
					}
					else
					{
						switch (num)
						{
						case 515:
						{
							NumberRecord numberRecord = new NumberRecord(this.ris);
							this.handleNumericCell(stringBuilder, numberRecord.Value);
							continue;
						}
						case 516:
							break;
						case 517:
							goto IL_1DA;
						case 518:
							goto IL_15A;
						case 519:
							goto IL_109;
						default:
							if (num == 638)
							{
								RKRecord rkrecord = new RKRecord(this.ris);
								this.handleNumericCell(stringBuilder, rkrecord.RKNumber);
								continue;
							}
							if (num != 1030)
							{
								goto IL_1DA;
							}
							goto IL_15A;
						}
					}
					OldLabelRecord oldLabelRecord = new OldLabelRecord(this.ris);
					oldLabelRecord.SetCodePage(codePage);
					stringBuilder.Append(oldLabelRecord.Value);
					stringBuilder.Append('\n');
					continue;
					IL_109:
					OldStringRecord oldStringRecord = new OldStringRecord(this.ris);
					oldStringRecord.SetCodePage(codePage);
					stringBuilder.Append(oldStringRecord.GetString());
					stringBuilder.Append('\n');
					continue;
					IL_15A:
					if (this.biffVersion == 5)
					{
						FormulaRecord formulaRecord = new FormulaRecord(this.ris);
						if (formulaRecord.CachedResultType == CellType.Numeric)
						{
							this.handleNumericCell(stringBuilder, formulaRecord.Value);
							continue;
						}
						continue;
					}
					else
					{
						OldFormulaRecord oldFormulaRecord = new OldFormulaRecord(this.ris);
						if (oldFormulaRecord.GetCachedResultType() == CellType.Numeric)
						{
							this.handleNumericCell(stringBuilder, oldFormulaRecord.Value);
							continue;
						}
						continue;
					}
					IL_1DA:
					this.ris.ReadFully(new byte[this.ris.Remaining]);
				}
				this.ris = null;
				this.Close();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004519 File Offset: 0x00002719
		protected void handleNumericCell(StringBuilder text, double value)
		{
			text.Append(value);
			text.Append('\n');
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000452C File Offset: 0x0000272C
		public void Close()
		{
			if (this.streamInput != null)
			{
				try
				{
					this.streamInput.Close();
				}
				catch (IOException)
				{
				}
				this.streamInput = null;
			}
			if (this.fsInput != null)
			{
				try
				{
					this.fsInput.Close();
				}
				catch (Exception)
				{
				}
				this.fsInput = null;
			}
		}

		// Token: 0x04000052 RID: 82
		private RecordInputStream ris;

		// Token: 0x04000053 RID: 83
		private Stream streamInput;

		// Token: 0x04000054 RID: 84
		private NPOIFSFileSystem fsInput;

		// Token: 0x04000055 RID: 85
		private int biffVersion;

		// Token: 0x04000056 RID: 86
		private int fileType;
	}
}
